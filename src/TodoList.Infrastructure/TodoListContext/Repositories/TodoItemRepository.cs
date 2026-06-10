using IT.Core.Data.Domain.Factories;
using IT.Core.Data.Ef.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Domain.TodoListContext.Entities;
using TodoList.Infrastructure.SharedContext.DbContexts;

namespace TodoList.Infrastructure.TodoListContext.Repositories;

public sealed class TodoItemRepository : EfRepository<AppDbContext, TodoItem>, ITodoItemRepository
{
    public TodoItemRepository(
        IConfiguration configuration,
        IDbContextFactory<AppDbContext> dbContextFactory,
        AppDbContext dbContext,
        IBulkAdapterFactory bulkAdapterFactory)
        : base(configuration, dbContextFactory, dbContext, bulkAdapterFactory) { }
}
