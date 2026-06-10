using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadeIncludeUsuarioAtualizacaoSpec<T> : Specification<T> where T : Entity
{
    public EntidadeIncludeUsuarioAtualizacaoSpec()
        => Query.Include(x => x.UsuarioAtualizacao!);
}
