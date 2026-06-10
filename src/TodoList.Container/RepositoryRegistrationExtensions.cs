using IT.Core.Data.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using TodoList.Infrastructure.SharedContext.DbContexts;

namespace TodoList.Container;

public static class RepositoryRegistrationExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
        => services.AddSealedImplementations(typeof(AppDbContext).Assembly, typeof(IRepository<>));
}
