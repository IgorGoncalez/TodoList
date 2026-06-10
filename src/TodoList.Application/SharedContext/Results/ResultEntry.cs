using IT.Core.Result.Domain.Definitions;

namespace TodoList.Application.SharedContext.Results;

public sealed record ResultEntry(Code Code, string Text)
{
    public Message AsError(string? field = null)   => Message.CreateError(Text, Code, field);
    public Message AsWarning(string? field = null) => Message.CreateWarning(Text, Code, field);
    public Message AsInfo(string? field = null)    => Message.CreateInfo(Text, Code, field);
}
