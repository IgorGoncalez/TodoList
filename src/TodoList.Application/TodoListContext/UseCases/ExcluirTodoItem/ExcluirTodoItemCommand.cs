using MediatR;
using TodoList.Application.SharedContext.Results;
using TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem;

public sealed record ExcluirTodoItemCommand(
    IReadOnlyList<TodoItemExcluirInputDto> Itens,
    int IdUsuario
) : IRequest<BulkResponse<TodoItemExcluirInputDto>>;
