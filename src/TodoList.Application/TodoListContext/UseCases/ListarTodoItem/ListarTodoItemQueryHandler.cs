using IT.Core.Data.Domain.Results;
using MediatR;
using TodoList.Application.SharedContext.Queries;
using TodoList.Application.TodoListContext.Queries;
using TodoList.Application.TodoListContext.Queries.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.ListarTodoItem;

public sealed class ListarTodoItemQueryHandler : IRequestHandler<ListarTodoItemQuery, PagedResult<TodoItemOutputDto>>
{
    private readonly ListarPipeline<TodoItemQueryParamsDto, TodoItemOutputDto> _pipeline;

    public ListarTodoItemQueryHandler(ITodoItemQuery query)
        => _pipeline = new ListarPipeline<TodoItemQueryParamsDto, TodoItemOutputDto>(query);

    public Task<PagedResult<TodoItemOutputDto>> Handle(ListarTodoItemQuery request, CancellationToken cancellationToken)
        => _pipeline.ExecuteAsync(request.Params, request.Page, request.PageSize, request.Sort, cancellationToken);
}
