using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItensPorStatusSpec : Specification<TodoItem>
{
    public TodoItensPorStatusSpec(IReadOnlyList<int> idsStatus)
        => Query.Where(x => idsStatus.Contains(x.IdStatus));
}
