using MediatR;
using TodoList.Application.SharedContext.Results;
using TodoList.Application.SharedContext.Validation;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Dtos;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Application.TodoListContext.UseCases.CriarTodoItem;

public sealed class CriarTodoItemCommandHandler
    : IRequestHandler<CriarTodoItemCommand, BulkResponse<TodoItemInputDto>>
{
    private readonly BulkValidator<TodoItemInputDto> _validator;
    private readonly ITodoItemRepository             _todoItemRepository;

    public CriarTodoItemCommandHandler(
        BulkValidator<TodoItemInputDto> validator,
        ITodoItemRepository             todoItemRepository)
    {
        _validator          = validator;
        _todoItemRepository = todoItemRepository;
    }

    public async Task<BulkResponse<TodoItemInputDto>> Handle(
        CriarTodoItemCommand request,
        CancellationToken cancellationToken)
    {
        var items = request.Itens;

        var validation = await _validator.ValidateAsync(items, cancellationToken);

        var aprovados = validation.Approved;
        if (aprovados.Count > 0)
        {
            var entidades = aprovados
                .Select(x => TodoItem.Create(
                    items[x.Index].Nome,
                    items[x.Index].Descricao,
                    items[x.Index].IdStatus,
                    request.IdUsuario))
                .ToList();

            await _todoItemRepository.BulkInsertAsync(entidades, cancellationToken: cancellationToken);
        }

        return BulkResponseBuilder<TodoItemInputDto>
            .For(items)
            .WithErrors(validation.Errors)
            .WithWarnings(validation.Warnings)
            .Build()
            .AddSummary($"{aprovados.Count} todo item(s) criado(s) com sucesso.");
    }
}
