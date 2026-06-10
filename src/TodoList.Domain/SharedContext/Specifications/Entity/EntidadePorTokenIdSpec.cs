using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadePorTokenIdSpec<T> : Specification<T> where T : Entity
{
    public EntidadePorTokenIdSpec(Guid tokenId)
        => Query.Where(x => x.TokenId == tokenId);
}
