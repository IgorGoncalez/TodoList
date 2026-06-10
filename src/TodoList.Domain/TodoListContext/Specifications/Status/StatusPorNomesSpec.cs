using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class StatusPorNomesSpec : Specification<Status>
{
    public StatusPorNomesSpec(IReadOnlyList<string> nomes)
        => Query.Where(x => nomes.Contains(x.Nome));
}
