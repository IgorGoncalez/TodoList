using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadePorUsuarioCriacaoSpec<T> : Specification<T> where T : Entity
{
    public EntidadePorUsuarioCriacaoSpec(int idUsuarioCriacao)
        => Query.Where(x => x.IdUsuarioCriacao == idUsuarioCriacao);
}
