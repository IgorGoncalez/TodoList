using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class StatusPorDescricaoSpec : Specification<Status>
{
    public StatusPorDescricaoSpec(string descricao)
        => Query.Where(x => x.Descricao == descricao);
}
