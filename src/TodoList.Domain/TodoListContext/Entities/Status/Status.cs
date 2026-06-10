using TodoList.Domain.SharedContext.Entities;
using TodoList.Domain.SharedContext.Exceptions;

namespace TodoList.Domain.TodoListContext.Entities;

public sealed partial class Status : Entity
{
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }

    private Status() { }

    private Status(string nome, string? descricao, int idUsuarioCriacao) : base(idUsuarioCriacao)
    {
        Nome = nome;
        Descricao = descricao;
    }

    public static Status Create(string nome, string? descricao, int idUsuarioCriacao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException(Erros.NomeObrigatorio);

        return new Status(nome.Trim(), descricao?.Trim(), idUsuarioCriacao);
    }
}
