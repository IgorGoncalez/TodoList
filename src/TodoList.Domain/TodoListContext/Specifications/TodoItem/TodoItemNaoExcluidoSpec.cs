using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItemNaoExcluidoSpec : Specification<TodoItem>
{
    public TodoItemNaoExcluidoSpec()
        => Query.Where(x => !x.Excluido);
}
