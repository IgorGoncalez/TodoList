namespace TodoList.Domain.SharedContext.Exceptions;

public sealed class DomainException : Exception
{
    public DomainError Error { get; }
    public string Code => Error.Code;

    public DomainException(DomainError error) : base(error.Message)
    {
        Error = error;
    }
}
