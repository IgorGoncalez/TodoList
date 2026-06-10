namespace TodoList.Domain.SharedContext.Interfaces;

public interface IExcluivel
{
    bool Excluido { get; }
    void Excluir(int idUsuarioAtualizacao);
}
