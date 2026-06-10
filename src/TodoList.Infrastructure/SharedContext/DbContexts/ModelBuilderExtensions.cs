using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace TodoList.Infrastructure.SharedContext.DbContexts;

internal static class ModelBuilderExtensions
{
    internal static ModelBuilder ApplySealedConfigurations(this ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly(),
            t => t.IsSealed);
}
