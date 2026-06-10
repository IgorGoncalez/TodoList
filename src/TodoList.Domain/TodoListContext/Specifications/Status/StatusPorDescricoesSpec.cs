using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class StatusPorDescricoesSpec : Specification<Status>
{
    public StatusPorDescricoesSpec(IReadOnlyList<string> descricoes)
        => Query.Where(x => x.Descricao != null && descricoes.Contains(x.Descricao));
}
