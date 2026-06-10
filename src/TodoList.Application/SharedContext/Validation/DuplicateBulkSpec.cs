using IT.Core.Result.Domain.Definitions;
using TodoList.Application.SharedContext.Results;

namespace TodoList.Application.SharedContext.Validation;

public sealed class DuplicateBulkSpec<TItem, TKey> : IBulkSpec<TItem>
{
    private readonly Func<TItem, TKey>  _keySelector;
    private readonly ResultEntry        _entry;
    private readonly string?            _field;
    private readonly Func<TItem, bool>? _filter;

    public DuplicateBulkSpec(
        Func<TItem, TKey>  keySelector,
        ResultEntry        entry,
        string?            field  = null,
        Func<TItem, bool>? filter = null)
    {
        _keySelector = keySelector;
        _entry       = entry;
        _field       = field;
        _filter      = filter;
    }

    public Task<IReadOnlyDictionary<int, Message>> ValidateAllAsync(
        IReadOnlyList<TItem> items,
        CancellationToken ct)
    {
        var candidates = items.Select((item, i) => (item, i));

        if (_filter != null)
            candidates = candidates.Where(x => _filter(x.item));

        var result = candidates
            .GroupBy(x => _keySelector(x.item))
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .ToDictionary(
                x => x.i,
                x => _entry.AsError(_field));

        return Task.FromResult<IReadOnlyDictionary<int, Message>>(result);
    }
}
