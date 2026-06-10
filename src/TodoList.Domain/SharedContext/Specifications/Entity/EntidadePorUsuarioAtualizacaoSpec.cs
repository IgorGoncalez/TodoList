using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadePorUsuarioAtualizacaoSpec<T> : Specification<T> where T : Entity
{
    public EntidadePorUsuarioAtualizacaoSpec(int idUsuarioAtualizacao)
        => Query.Where(x => x.IdUsuarioAtualizacao == idUsuarioAtualizacao);
}
