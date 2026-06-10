using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItensPorDescricoesSpec : Specification<TodoItem>
{
    public TodoItensPorDescricoesSpec(IReadOnlyList<string> descricoes)
        => Query.Where(x => x.Descricao != null && descricoes.Contains(x.Descricao));
}
