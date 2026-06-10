using IT.Core.Data.Domain.Configurations;
using IT.Core.Data.Domain.Results;
using MediatR;
using TodoList.Application.TodoListContext.Queries.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.ListarTodoItem;

public sealed record ListarTodoItemQuery(
    TodoItemQueryParamsDto? Params,
    int?                    Page,
    int?                    PageSize,
    IList<SortOptions>?     Sort
) : IRequest<PagedResult<TodoItemOutputDto>>;
