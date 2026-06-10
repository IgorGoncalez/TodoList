using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadeIncludeUsuarioCriacaoSpec<T> : Specification<T> where T : Entity
{
    public EntidadeIncludeUsuarioCriacaoSpec()
        => Query.Include(x => x.UsuarioCriacao!);
}
