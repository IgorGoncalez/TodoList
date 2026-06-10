using IT.Core.Result.Domain.Definitions;

namespace TodoList.Application.SharedContext.Validation;

public sealed class BulkValidationResult<TItem>
{
    private readonly IReadOnlyList<TItem> _items;
    private readonly IReadOnlyDictionary<int, IReadOnlyList<Message>> _errors;
    private readonly IReadOnlyDictionary<int, IReadOnlyList<Message>> _warnings;

    public BulkValidationResult(
        IReadOnlyList<TItem> items,
        IReadOnlyDictionary<int, IReadOnlyList<Message>> errors,
        IReadOnlyDictionary<int, IReadOnlyList<Message>> warnings)
    {
        _items    = items;
        _errors   = errors;
        _warnings = warnings;
    }

    public IReadOnlyList<(int Index, TItem Item)> Approved =>
        _items
            .Select((item, i) => (i, item))
            .Where(x => !_errors.ContainsKey(x.i))
            .Select(x => (x.i, x.item))
            .ToList();

    public IReadOnlyDictionary<int, IReadOnlyList<Message>> Errors   => _errors;
    public IReadOnlyDictionary<int, IReadOnlyList<Message>> Warnings => _warnings;
}
