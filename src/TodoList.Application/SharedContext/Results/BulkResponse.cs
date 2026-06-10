using IT.Core.Result.Domain.Responses;

namespace TodoList.Application.SharedContext.Results;

public sealed class BulkResponse<T> : ResultResponse
{
    public int TotalSent   { get; init; }
    public int TotalSaved  { get; init; }
    public int TotalErrors { get; init; }
    public IReadOnlyList<BulkItemResponse<T>> Items { get; init; } = [];
}
