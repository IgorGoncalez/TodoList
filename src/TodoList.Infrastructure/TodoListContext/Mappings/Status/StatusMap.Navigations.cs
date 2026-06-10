using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Infrastructure.TodoListContext.Mappings;

public sealed partial class StatusMap
{
    partial void ConfigureNavigations(EntityTypeBuilder<Status> builder)
    {
        builder.HasMany(x => x.Itens)
            .WithOne(x => x.Status)
            .HasForeignKey(x => x.IdStatus)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.UsuarioCriacao)
            .WithMany()
            .HasForeignKey(x => x.IdUsuarioCriacao)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.UsuarioAtualizacao)
            .WithMany()
            .HasForeignKey(x => x.IdUsuarioAtualizacao)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
