namespace TodoList.Domain.TodoListContext.Entities;

public sealed partial class Status
{
    public IList<TodoItem> Itens { get; private set; } = [];
}
