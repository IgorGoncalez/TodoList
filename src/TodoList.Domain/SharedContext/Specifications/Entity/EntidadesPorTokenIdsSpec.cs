using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadesPorTokenIdsSpec<T> : Specification<T> where T : Entity
{
    public EntidadesPorTokenIdsSpec(IReadOnlyList<Guid> tokenIds)
        => Query.Where(x => tokenIds.Contains(x.TokenId));
}
