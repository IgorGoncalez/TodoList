using MediatR;
using TodoList.Application.TodoListContext.Queries.Dtos;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Domain.SharedContext.Specifications;
using TodoList.Domain.TodoListContext.Entities;
using TodoList.Domain.TodoListContext.Specifications;

namespace TodoList.Application.TodoListContext.UseCases.ConsultarTodoItem;

public sealed class ConsultarTodoItemQueryHandler : IRequestHandler<ConsultarTodoItemQuery, TodoItemOutputDto?>
{
    private readonly ITodoItemRepository _todoItemRepository;

    public ConsultarTodoItemQueryHandler(ITodoItemRepository todoItemRepository)
        => _todoItemRepository = todoItemRepository;

    public async Task<TodoItemOutputDto?> Handle(ConsultarTodoItemQuery request, CancellationToken cancellationToken)
    {
        var spec = new EntidadePorIdSpec<TodoItem>(request.Id)
            .And(new TodoItemNaoExcluidoSpec())
            .And(new TodoItemIncludeStatusSpec());

        var todoItem = (await _todoItemRepository.GetBySpecificationAsync(spec, cancellationToken))
            .FirstOrDefault();

        if (todoItem is null)
            return null;

        return new TodoItemOutputDto
        {
            Id         = todoItem.Id,
            Nome       = todoItem.Nome,
            Descricao  = todoItem.Descricao,
            IdStatus   = todoItem.IdStatus,
            NomeStatus = todoItem.Status?.Nome ?? string.Empty,
        };
    }
}
