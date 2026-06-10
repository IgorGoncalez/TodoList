using IT.Core.Data.Domain.Queries;
using Microsoft.Extensions.DependencyInjection;
using TodoList.Infrastructure.SharedContext.DbContexts;

namespace TodoList.Container;

public static class QueryRegistrationExtensions
{
    public static IServiceCollection AddQueries(this IServiceCollection services)
        => services.AddSealedImplementations(typeof(AppDbContext).Assembly, typeof(IQuery<>), typeof(IQuery<,>));
}
