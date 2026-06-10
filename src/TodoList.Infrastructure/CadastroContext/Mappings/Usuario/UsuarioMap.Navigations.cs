using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoList.Domain.CadastroContext.Entities;

namespace TodoList.Infrastructure.CadastroContext.Mappings;

public sealed partial class UsuarioMap
{
    partial void ConfigureNavigations(EntityTypeBuilder<Usuario> builder)
    {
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
