using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadesPorUsuariosCriacaoSpec<T> : Specification<T> where T : Entity
{
    public EntidadesPorUsuariosCriacaoSpec(IReadOnlyList<int> idsUsuarioCriacao)
        => Query.Where(x => idsUsuarioCriacao.Contains(x.IdUsuarioCriacao));
}
