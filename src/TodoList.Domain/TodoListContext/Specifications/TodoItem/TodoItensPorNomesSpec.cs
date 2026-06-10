using Ardalis.Specification;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Domain.TodoListContext.Specifications;

public sealed class TodoItensPorNomesSpec : Specification<TodoItem>
{
    public TodoItensPorNomesSpec(IReadOnlyList<string> nomes)
        => Query.Where(x => nomes.Contains(x.Nome));
}
