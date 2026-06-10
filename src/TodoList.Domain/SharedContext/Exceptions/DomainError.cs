namespace TodoList.Domain.SharedContext.Exceptions;

public sealed record DomainError(string Code, string Message);
