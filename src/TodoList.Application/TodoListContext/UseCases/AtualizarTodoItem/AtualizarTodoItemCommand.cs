using MediatR;
using TodoList.Application.SharedContext.Results;
using TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem;

public sealed record AtualizarTodoItemCommand(
    TodoItemAtualizarInputDto Item,
    int IdUsuario
) : IRequest<BulkResponse<TodoItemAtualizarInputDto>>;
