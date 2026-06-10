using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadesPorIdsSpec<T> : Specification<T> where T : Entity
{
    public EntidadesPorIdsSpec(IReadOnlyList<int> ids)
        => Query.Where(x => ids.Contains(x.Id));
}
