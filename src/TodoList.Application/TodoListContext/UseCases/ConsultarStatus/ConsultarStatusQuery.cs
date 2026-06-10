using MediatR;
using TodoList.Application.TodoListContext.UseCases.ConsultarStatus.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.ConsultarStatus;

public sealed record ConsultarStatusQuery(int Id) : IRequest<StatusOutputDto?>;
