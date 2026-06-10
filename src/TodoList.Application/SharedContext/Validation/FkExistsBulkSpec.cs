using IT.Core.Data.Domain.Repositories;
using IT.Core.Result.Domain.Definitions;
using TodoList.Application.SharedContext.Results;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Application.SharedContext.Validation;

public class FkExistsBulkSpec<TItem, TEntity, TId> : IBulkSpec<TItem>
    where TEntity : Entity<TId>
    where TId : notnull, IEquatable<TId>
{
    private readonly IRepository<TEntity> _repository;
    private readonly Func<TItem, TId>     _fkSelector;
    private readonly ResultEntry          _entry;
    private readonly string               _field;
    private readonly bool                 _isolated;

    public FkExistsBulkSpec(
        IRepository<TEntity> repository,
        Func<TItem, TId>     fkSelector,
        ResultEntry          entry,
        string               field,
        bool                 isolated = false)
    {
        _repository = repository;
        _fkSelector = fkSelector;
        _entry      = entry;
        _field      = field;
        _isolated   = isolated;
    }

    public async Task<IReadOnlyDictionary<int, Message>> ValidateAllAsync(
        IReadOnlyList<TItem> items,
        CancellationToken ct)
    {
        var ids = items.Select(_fkSelector).Distinct();
        var entities = _isolated
            ? await _repository.GetByIdsIsolatedAsync<TId>(ids, ct)
            : await _repository.GetByIdsAsync<TId>(ids, ct);
        var existingIds = entities.Select(e => e.Id).ToHashSet();

        return items
            .Select((item, i) => (item, i))
            .Where(x => !existingIds.Contains(_fkSelector(x.item)))
            .ToDictionary(
                x => x.i,
                x => _entry.AsError(_field));
    }
}

public sealed class FkExistsBulkSpec<TItem, TEntity> : FkExistsBulkSpec<TItem, TEntity, int>
    where TEntity : Entity
{
    public FkExistsBulkSpec(
        IRepository<TEntity> repository,
        Func<TItem, int>     fkSelector,
        ResultEntry          entry,
        string               field,
        bool                 isolated = false)
        : base(repository, fkSelector, entry, field, isolated) { }
}
