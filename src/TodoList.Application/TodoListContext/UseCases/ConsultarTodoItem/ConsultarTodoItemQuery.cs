using MediatR;
using TodoList.Application.TodoListContext.Queries.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.ConsultarTodoItem;

public sealed record ConsultarTodoItemQuery(int Id) : IRequest<TodoItemOutputDto?>;
