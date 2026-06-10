using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItemPorStatusSpec : Specification<TodoItem>
{
    public TodoItemPorStatusSpec(int idStatus)
        => Query.Where(x => x.IdStatus == idStatus);
}
