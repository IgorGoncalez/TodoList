using IT.Core.Result.Domain.Definitions;
using TodoList.Application.SharedContext.Results;

namespace TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem;

public static class ExcluirTodoItemResultContext
{
    private const string Ctx = "TODOITEM_EXCLUIR";

    public static readonly ResultEntry TodoItemNaoEncontrado = new(
        new Code(Ctx, "TODOITEM_NAO_ENCONTRADO"),
        "O todo item informado não foi encontrado.");
}
