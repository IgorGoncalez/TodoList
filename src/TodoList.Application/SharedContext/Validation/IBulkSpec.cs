using IT.Core.Result.Domain.Definitions;

namespace TodoList.Application.SharedContext.Validation;

public interface IBulkSpec<TItem>
{
    Task<IReadOnlyDictionary<int, Message>> ValidateAllAsync(
        IReadOnlyList<TItem> items,
        CancellationToken ct);
}
