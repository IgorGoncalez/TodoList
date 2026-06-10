using Ardalis.Specification;
using TodoList.Domain.CadastroContext.Entities;

namespace TodoList.Domain.CadastroContext.Specifications;

public sealed class UsuarioPorNomeSpec : Specification<Usuario>
{
    public UsuarioPorNomeSpec(string nome)
        => Query.Where(x => x.Nome == nome);
}
