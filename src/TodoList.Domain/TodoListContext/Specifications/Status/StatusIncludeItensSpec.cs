using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class StatusIncludeItensSpec : Specification<Status>
{
    public StatusIncludeItensSpec() => Query.Include(x => x.Itens);
}
