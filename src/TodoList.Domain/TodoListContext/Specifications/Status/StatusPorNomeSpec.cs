using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class StatusPorNomeSpec : Specification<Status>
{
    public StatusPorNomeSpec(string nome)
        => Query.Where(x => x.Nome == nome);
}
