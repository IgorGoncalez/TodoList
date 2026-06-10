using MediatR;
using TodoList.Application.SharedContext.Results;
using TodoList.Application.SharedContext.Validation;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem;

public sealed class AtualizarTodoItemCommandHandler
    : IRequestHandler<AtualizarTodoItemCommand, BulkResponse<TodoItemAtualizarInputDto>>
{
    private readonly BulkValidator<TodoItemAtualizarInputDto> _validator;
    private readonly ITodoItemRepository                      _todoItemRepository;

    public AtualizarTodoItemCommandHandler(
        BulkValidator<TodoItemAtualizarInputDto> validator,
        ITodoItemRepository                      todoItemRepository)
    {
        _validator          = validator;
        _todoItemRepository = todoItemRepository;
    }

    public async Task<BulkResponse<TodoItemAtualizarInputDto>> Handle(
        AtualizarTodoItemCommand request,
        CancellationToken cancellationToken)
    {
        var items = new[] { request.Item };

        var validation = await _validator.ValidateAsync(items, cancellationToken);

        var aprovados   = validation.Approved;
        var atualizados = 0;

        if (aprovados.Count > 0)
        {
            var ids = aprovados.Select(x => items[x.Index].Id).ToList();
            var entidades = await _todoItemRepository.GetByIdsAsync<int>(ids, cancellationToken);
            var entidadesPorId = entidades.ToDictionary(e => e.Id);

            var comAlteracao = aprovados
                .Select(x => (Dto: items[x.Index], Entidade: entidadesPorId[items[x.Index].Id]))
                .Where(x => x.Dto.HasChanges(x.Entidade))
                .ToList();

            foreach (var (dto, entidade) in comAlteracao)
                dto.Apply(entidade, request.IdUsuario);

            if (comAlteracao.Count > 0)
                await _todoItemRepository.BulkUpdateAsync(
                    comAlteracao.Select(x => x.Entidade).ToList(),
                    cancellationToken: cancellationToken);

            atualizados = comAlteracao.Count;
        }

        return BulkResponseBuilder<TodoItemAtualizarInputDto>
            .For(items)
            .WithErrors(validation.Errors)
            .WithWarnings(validation.Warnings)
            .Build()
            .AddSummary($"{atualizados} todo item(s) atualizado(s) com sucesso.");
    }
}
