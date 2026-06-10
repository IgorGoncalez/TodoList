using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadePorDataCriacaoSpec<T> : Specification<T> where T : Entity
{
    public EntidadePorDataCriacaoSpec(DateTime dataCriacao)
        => Query.Where(x => x.DataCriacao == dataCriacao);
}
