using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Infrastructure.TodoListContext.Mappings;

public sealed partial class StatusMap : IEntityTypeConfiguration<Status>
{
    public void Configure(EntityTypeBuilder<Status> builder)
    {
        builder.ToTable("Status", "Application");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnType("int")
            .IsRequired()
            .HasColumnName("Id");

        builder.Property(x => x.TokenId)
            .HasColumnType("uniqueidentifier")
            .IsRequired()
            .ValueGeneratedOnAdd()
            .HasColumnName("TokenId");

        builder.Property(x => x.Nome)
            .HasColumnType("varchar(256)")
            .IsRequired()
            .HasColumnName("Nome");

        builder.Property(x => x.Descricao)
            .HasColumnType("varchar(1024)")
            .IsRequired(false)
            .HasColumnName("Descricao");

        builder.Property(x => x.IdUsuarioCriacao)
            .HasColumnType("int")
            .IsRequired()
            .HasColumnName("IdUsuarioCriacao");

        builder.Property(x => x.DataCriacao)
            .HasColumnType("datetime")
            .IsRequired()
            .HasColumnName("DataCriacao");

        builder.Property(x => x.IdUsuarioAtualizacao)
            .HasColumnType("int")
            .IsRequired()
            .HasColumnName("IdUsuarioAtualizacao");

        builder.Property(x => x.DataAtualizacao)
            .HasColumnType("datetime")
            .IsRequired()
            .HasColumnName("DataAtualizacao");

        ConfigureNavigations(builder);
    }

    partial void ConfigureNavigations(EntityTypeBuilder<Status> builder);
}
