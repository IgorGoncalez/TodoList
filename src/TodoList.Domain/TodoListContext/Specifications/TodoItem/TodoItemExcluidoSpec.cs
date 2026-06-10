using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItemExcluidoSpec : Specification<TodoItem>
{
    public TodoItemExcluidoSpec()
        => Query.Where(x => x.Excluido);
}
