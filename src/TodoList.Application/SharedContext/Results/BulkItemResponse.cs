using IT.Core.Result.Domain.Definitions;

namespace TodoList.Application.SharedContext.Results;

public sealed class BulkItemResponse<T>
{
    public int Line { get; init; }
    public T Original { get; init; } = default!;
    public bool Success { get; init; }
    public IReadOnlyList<Message> Errors   { get; init; } = [];
    public IReadOnlyList<Message> Warnings { get; init; } = [];
}
