using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadesPorUsuariosAtualizacaoSpec<T> : Specification<T> where T : Entity
{
    public EntidadesPorUsuariosAtualizacaoSpec(IReadOnlyList<int> idsUsuarioAtualizacao)
        => Query.Where(x => idsUsuarioAtualizacao.Contains(x.IdUsuarioAtualizacao));
}
