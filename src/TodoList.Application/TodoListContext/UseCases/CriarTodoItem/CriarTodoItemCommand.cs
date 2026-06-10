using MediatR;
using TodoList.Application.SharedContext.Results;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.CriarTodoItem;

public sealed record CriarTodoItemCommand(
    IReadOnlyList<TodoItemInputDto> Itens,
    int IdUsuario
) : IRequest<BulkResponse<TodoItemInputDto>>;
