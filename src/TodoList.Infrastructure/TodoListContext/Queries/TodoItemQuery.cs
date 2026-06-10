using IT.Core.Data.Ef.Queries;
using Microsoft.EntityFrameworkCore;
using TodoList.Application.TodoListContext.Queries;
using TodoList.Application.TodoListContext.Queries.Dtos;
using TodoList.Domain.TodoListContext.Entities;
using TodoList.Infrastructure.SharedContext.DbContexts;

namespace TodoList.Infrastructure.TodoListContext.Queries;

public sealed class TodoItemQuery : EfQuery<TodoItemQueryParamsDto, TodoItemOutputDto>, ITodoItemQuery
{
    private readonly AppDbContext _dbContext;

    public TodoItemQuery(AppDbContext dbContext) => _dbContext = dbContext;

    public override IQueryable<TodoItemOutputDto> AsQueryable(TodoItemQueryParamsDto? parameters = null)
    {
        var query = _dbContext.TodoItems
            .AsNoTracking()
            .Where(x => !x.Excluido);

        if (parameters is not null)
        {
            if (!string.IsNullOrWhiteSpace(parameters.Nome))
                query = query.Where(x => x.Nome.Contains(parameters.Nome));

            if (parameters.IdStatus.HasValue)
                query = query.Where(x => x.IdStatus == parameters.IdStatus.Value);
        }

        return query.Select(x => new TodoItemOutputDto
        {
            Id         = x.Id,
            Nome       = x.Nome,
            Descricao  = x.Descricao,
            IdStatus   = x.IdStatus,
            NomeStatus = x.Status != null ? x.Status.Nome : string.Empty,
        });
    }
}
