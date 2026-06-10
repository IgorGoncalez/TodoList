using IT.Core.Result.Domain.Definitions;
using TodoList.Application.SharedContext.Validation;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Dtos;
using TodoList.Domain.SharedContext.Specifications;
using TodoList.Domain.TodoListContext.Specifications;

namespace TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Specs;

public sealed class NomeUnicoBulkSpec : IBulkSpec<TodoItemInputDto>
{
    private readonly ITodoItemRepository _todoItemRepository;

    public NomeUnicoBulkSpec(ITodoItemRepository todoItemRepository)
        => _todoItemRepository = todoItemRepository;

    public async Task<IReadOnlyDictionary<int, Message>> ValidateAllAsync(
        IReadOnlyList<TodoItemInputDto> items,
        CancellationToken ct)
    {
        var nomes = items.Select(x => x.Nome).Distinct().ToList();

        var existentes = (await _todoItemRepository.GetBySpecificationAsync(
                new TodoItensPorNomesSpec(nomes)
                    .And(new TodoItemNaoExcluidoSpec()), ct))
            .Select(x => x.Nome)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return (
            from x in items.Select((item, i) => (item, i))
            where existentes.Contains(x.item.Nome)
            select x
        ).ToDictionary(
            x => x.i,
            x => CriarTodoItemResultContext.NomeJaCadastrado.AsError(nameof(TodoItemInputDto.Nome)));
    }
}
