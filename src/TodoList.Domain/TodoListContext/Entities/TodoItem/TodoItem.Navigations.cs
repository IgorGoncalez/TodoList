namespace TodoList.Domain.TodoListContext.Entities;

public sealed partial class TodoItem
{
    public Status? Status { get; private set; }
}
