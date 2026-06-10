using IT.Core.Result.Domain.Definitions;

namespace TodoList.Application.SharedContext.Results;

public sealed class BulkResponseBuilder<TItem>
{
    private readonly IReadOnlyList<TItem> _items;
    private IReadOnlyDictionary<int, IReadOnlyList<Message>> _errors   = new Dictionary<int, IReadOnlyList<Message>>();
    private IReadOnlyDictionary<int, IReadOnlyList<Message>> _warnings = new Dictionary<int, IReadOnlyList<Message>>();

    private BulkResponseBuilder(IReadOnlyList<TItem> items) => _items = items;

    public static BulkResponseBuilder<TItem> For(IReadOnlyList<TItem> items) => new(items);

    public BulkResponseBuilder<TItem> WithErrors(IReadOnlyDictionary<int, IReadOnlyList<Message>> errors)
    {
        _errors = errors;
        return this;
    }

    public BulkResponseBuilder<TItem> WithWarnings(IReadOnlyDictionary<int, IReadOnlyList<Message>> warnings)
    {
        _warnings = warnings;
        return this;
    }

    public BulkResponse<TItem> Build()
    {
        var itemResults = _items
            .Select((item, i) =>
            {
                var errors   = _errors.TryGetValue(i, out var e)   ? e : (IReadOnlyList<Message>)[];
                var warnings = _warnings.TryGetValue(i, out var w) ? w : (IReadOnlyList<Message>)[];

                return new BulkItemResponse<TItem>
                {
                    Line     = i + 1,
                    Original = item,
                    Success  = errors.Count == 0,
                    Errors   = errors,
                    Warnings = warnings,
                };
            })
            .ToList();

        return new BulkResponse<TItem>
        {
            TotalSent   = _items.Count,
            TotalSaved  = itemResults.Count(x => x.Success),
            TotalErrors = itemResults.Count(x => !x.Success),
            Items       = itemResults,
        };
    }
}
