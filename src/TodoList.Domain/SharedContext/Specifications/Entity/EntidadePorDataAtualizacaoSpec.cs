using Ardalis.Specification;
using TodoList.Domain.SharedContext.Entities;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class EntidadePorDataAtualizacaoSpec<T> : Specification<T> where T : Entity
{
    public EntidadePorDataAtualizacaoSpec(DateTime dataAtualizacao)
        => Query.Where(x => x.DataAtualizacao == dataAtualizacao);
}
