using Ardalis.Specification;
using TodoList.Domain.CadastroContext.Entities;

namespace TodoList.Domain.CadastroContext.Specifications;

public sealed class UsuariosPorNomesSpec : Specification<Usuario>
{
    public UsuariosPorNomesSpec(IReadOnlyList<string> nomes)
        => Query.Where(x => nomes.Contains(x.Nome));
}
