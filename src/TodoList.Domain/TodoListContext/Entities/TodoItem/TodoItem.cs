using TodoList.Domain.SharedContext.Entities;
using TodoList.Domain.SharedContext.Exceptions;
using TodoList.Domain.SharedContext.Interfaces;

namespace TodoList.Domain.TodoListContext.Entities;

public sealed partial class TodoItem : Entity, IExcluivel
{
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public int IdStatus { get; private set; }
    public bool Excluido { get; private set; }

    private TodoItem() { }

    private TodoItem(string nome, string? descricao, int idStatus, int idUsuarioCriacao) : base(idUsuarioCriacao)
    {
        Nome = nome;
        Descricao = descricao;
        IdStatus = idStatus;
    }

    public static TodoItem Create(string nome, string? descricao, int idStatus, int idUsuarioCriacao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException(Erros.NomeObrigatorio);

        if (idStatus == 0)
            throw new DomainException(Erros.StatusObrigatorio);

        return new TodoItem(nome.Trim(), descricao?.Trim(), idStatus, idUsuarioCriacao);
    }

    public void AtualizarDescricao(string? descricao, int idUsuarioAtualizacao)
    {
        Descricao = descricao;
        AtualizarUsuarioAtualizacao(idUsuarioAtualizacao);
    }

    public void AtualizarStatus(int idStatus, int idUsuarioAtualizacao)
    {
        IdStatus = idStatus;
        AtualizarUsuarioAtualizacao(idUsuarioAtualizacao);
    }

    public void Excluir(int idUsuarioAtualizacao)
    {
        Excluido = true;
        AtualizarUsuarioAtualizacao(idUsuarioAtualizacao);
    }
}
