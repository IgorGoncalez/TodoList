using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItemPorDescricaoSpec : Specification<TodoItem>
{
    public TodoItemPorDescricaoSpec(string descricao)
        => Query.Where(x => x.Descricao == descricao);
}
