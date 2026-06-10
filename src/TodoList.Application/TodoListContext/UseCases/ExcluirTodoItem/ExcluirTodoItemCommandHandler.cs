using MediatR;
using TodoList.Application.SharedContext.Results;
using TodoList.Application.SharedContext.Validation;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem;

public sealed class ExcluirTodoItemCommandHandler
    : IRequestHandler<ExcluirTodoItemCommand, BulkResponse<TodoItemExcluirInputDto>>
{
    private readonly BulkValidator<TodoItemExcluirInputDto> _validator;
    private readonly ITodoItemRepository                    _todoItemRepository;

    public ExcluirTodoItemCommandHandler(
        BulkValidator<TodoItemExcluirInputDto> validator,
        ITodoItemRepository                    todoItemRepository)
    {
        _validator          = validator;
        _todoItemRepository = todoItemRepository;
    }

    public async Task<BulkResponse<TodoItemExcluirInputDto>> Handle(
        ExcluirTodoItemCommand request,
        CancellationToken cancellationToken)
    {
        var items = request.Itens;

        var validation = await _validator.ValidateAsync(items, cancellationToken);

        var aprovados = validation.Approved;
        if (aprovados.Count > 0)
        {
            var ids = aprovados.Select(x => items[x.Index].Id).ToList();
            var entidades = (await _todoItemRepository.GetByIdsAsync<int>(ids, cancellationToken)).ToList();

            foreach (var entidade in entidades)
                entidade.Excluir(request.IdUsuario);

            await _todoItemRepository.BulkUpdateAsync(entidades, cancellationToken: cancellationToken);
        }

        return BulkResponseBuilder<TodoItemExcluirInputDto>
            .For(items)
            .WithErrors(validation.Errors)
            .WithWarnings(validation.Warnings)
            .Build()
            .AddSummary($"{aprovados.Count} todo item(s) excluído(s) com sucesso.");
    }
}
