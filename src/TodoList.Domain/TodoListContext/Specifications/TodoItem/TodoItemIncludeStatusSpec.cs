using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItemIncludeStatusSpec : Specification<TodoItem>
{
    public TodoItemIncludeStatusSpec()
        => Query.Include(x => x.Status!);
}
