using TodoList.Domain.CadastroContext.Entities;

namespace TodoList.Domain.SharedContext.Entities;

public abstract partial class Entity<TId> where TId : IEquatable<TId>
{
    public Usuario? UsuarioCriacao { get; private set; }
    public Usuario? UsuarioAtualizacao { get; private set; }
}
