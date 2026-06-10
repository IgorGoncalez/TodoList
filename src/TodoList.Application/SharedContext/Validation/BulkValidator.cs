using FluentValidation;
using IT.Core.Result.Domain.Definitions;

namespace TodoList.Application.SharedContext.Validation;

public sealed class BulkValidator<TItem>
{
    private readonly IValidator<TItem>           _fluentValidator;
    private readonly BulkSpecPipeline<TItem>     _errorPipeline;
    private readonly BulkWarnSpecPipeline<TItem> _warnPipeline;

    public BulkValidator(
        IValidator<TItem>            fluentValidator,
        BulkSpecPipeline<TItem>      errorPipeline,
        BulkWarnSpecPipeline<TItem>  warnPipeline)
    {
        _fluentValidator = fluentValidator;
        _errorPipeline   = errorPipeline;
        _warnPipeline    = warnPipeline;
    }

    public async Task<BulkValidationResult<TItem>> ValidateAsync(
        IReadOnlyList<TItem> items,
        CancellationToken ct)
    {
        var fluentTask = RunFluentAsync(items, ct);
        var errorTask  = _errorPipeline.ExecuteAsync(items, ct);
        var warnTask   = _warnPipeline.ExecuteAsync(items, ct);

        await Task.WhenAll(fluentTask, errorTask, warnTask);

        var mergedErrors = Merge(await fluentTask, await errorTask);

        return new BulkValidationResult<TItem>(items, mergedErrors, await warnTask);
    }

    private async Task<IReadOnlyDictionary<int, IReadOnlyList<Message>>> RunFluentAsync(
        IReadOnlyList<TItem> items,
        CancellationToken ct)
    {
        var errors = new Dictionary<int, IReadOnlyList<Message>>();
        for (var i = 0; i < items.Count; i++)
        {
            var result = await _fluentValidator.ValidateAsync(items[i], ct);
            if (!result.IsValid)
            {
                errors[i] = result.Errors
                    .Select(e => Message.CreateError(
                        e.ErrorMessage,
                        e.CustomState is Code code ? code : null!,
                        string.IsNullOrEmpty(e.PropertyName) ? null : e.PropertyName))
                    .ToList();
            }
        }
        return errors;
    }

    private static IReadOnlyDictionary<int, IReadOnlyList<Message>> Merge(
        IReadOnlyDictionary<int, IReadOnlyList<Message>> a,
        IReadOnlyDictionary<int, IReadOnlyList<Message>> b)
    {
        var result = a.ToDictionary(kv => kv.Key, kv => kv.Value.ToList());
        foreach (var (i, msgs) in b)
        {
            if (result.TryGetValue(i, out var list))
                list.AddRange(msgs);
            else
                result[i] = msgs.ToList();
        }
        return result.ToDictionary(kv => kv.Key, kv => (IReadOnlyList<Message>)kv.Value);
    }
}
