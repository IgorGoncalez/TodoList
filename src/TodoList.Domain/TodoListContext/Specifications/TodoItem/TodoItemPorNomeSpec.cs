using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItemPorNomeSpec : Specification<TodoItem>
{
    public TodoItemPorNomeSpec(string nome)
        => Query.Where(x => x.Nome == nome);
}
