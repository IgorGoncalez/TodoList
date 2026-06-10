using Microsoft.EntityFrameworkCore;
using TodoList.Domain.CadastroContext.Entities;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Infrastructure.SharedContext.DbContexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario>  Usuarios  { get; init; }
    public DbSet<Status>   Status    { get; init; }
    public DbSet<TodoItem> TodoItems { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplySealedConfigurations();
    }
}
