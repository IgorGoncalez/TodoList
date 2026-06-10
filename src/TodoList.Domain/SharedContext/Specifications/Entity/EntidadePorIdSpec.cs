using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadePorIdSpec<T> : Specification<T> where T : Entity
{
    public EntidadePorIdSpec(int id)
        => Query.Where(x => x.Id == id);
}
