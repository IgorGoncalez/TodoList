using IT.Core.DependencyInjection.Domain.Containers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem;
using TodoList.Infrastructure.SharedContext.DbContexts;

namespace TodoList.Container;

public class ApplicationContainer : IBaseContainer
{
    public void AddServices(IServiceCollection services, IConfiguration? configuration = null)
    {
        if (configuration is not null)
            services.AddSingleton(configuration);

        void ConfigureDbContext(DbContextOptionsBuilder options)
            => options.UseSqlServer(configuration?.GetConnectionString("DefaultConnection"));

        services.AddDbContextFactory<AppDbContext>(ConfigureDbContext);
        services.AddScoped(sp => sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

        services.AddRepositories();
        services.AddQueries();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CriarTodoItemCommand).Assembly));
    }
}
