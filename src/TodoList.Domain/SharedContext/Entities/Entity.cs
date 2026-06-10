using TodoList.Domain.SharedContext.Events;

namespace TodoList.Domain.SharedContext.Entities;

public abstract partial class Entity<TId> where TId : IEquatable<TId>
{
    private readonly List<IDomainEvent> _eventos = [];

    protected Entity() { }

    protected Entity(int idUsuarioCriacao)
    {
        IdUsuarioCriacao = idUsuarioCriacao;
        DataCriacao = DateTime.Now;
        AtualizarUsuarioAtualizacao(idUsuarioCriacao);
    }

    public TId Id { get; init; } = default!;
    public Guid TokenId { get; init; }

    public int IdUsuarioCriacao { get; init; }
    public DateTime DataCriacao { get; init; }

    public int IdUsuarioAtualizacao { get; private set; }
    public DateTime DataAtualizacao { get; private set; }

    public IReadOnlyList<IDomainEvent> Eventos => _eventos.AsReadOnly();

    public void AtualizarUsuarioAtualizacao(int idUsuarioAtualizacao)
    {
        IdUsuarioAtualizacao = idUsuarioAtualizacao;
        DataAtualizacao = DateTime.Now;
    }

    protected void AdicionarEvento(IDomainEvent evento) => _eventos.Add(evento);

    public void LimparEventos() => _eventos.Clear();
}

public abstract partial class Entity : Entity<int>
{
    protected Entity() { }
    protected Entity(int idUsuarioCriacao) : base(idUsuarioCriacao) { }
}
