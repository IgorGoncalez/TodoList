using TodoList.Domain.SharedContext.Entities;
using TodoList.Domain.SharedContext.Exceptions;

namespace TodoList.Domain.CadastroContext.Entities;

public sealed partial class Usuario : Entity
{
    public string Nome { get; private set; } = string.Empty;

    private Usuario() { }

    private Usuario(string nome, int idUsuarioCriacao) : base(idUsuarioCriacao)
    {
        Nome = nome;
    }

    public static Usuario Create(string nome, int idUsuarioCriacao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException(Erros.NomeObrigatorio);

        return new Usuario(nome.Trim(), idUsuarioCriacao);
    }
}
