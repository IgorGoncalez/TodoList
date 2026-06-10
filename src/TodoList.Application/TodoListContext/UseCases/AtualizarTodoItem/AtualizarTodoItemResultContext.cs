using IT.Core.Result.Domain.Definitions;
using TodoList.Application.SharedContext.Results;

namespace TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem;

public static class AtualizarTodoItemResultContext
{
    private const string Ctx = "TODOITEM_ATUALIZAR";

    public static readonly ResultEntry StatusObrigatorio = new(
        new Code(Ctx, "STATUS_OBRIGATORIO"),
        "O status do todo item não foi informado.");

    public static readonly ResultEntry TodoItemNaoEncontrado = new(
        new Code(Ctx, "TODOITEM_NAO_ENCONTRADO"),
        "O todo item informado não foi encontrado.");

    public static readonly ResultEntry StatusInvalido = new(
        new Code(Ctx, "STATUS_INVALIDO"),
        "O status informado não existe.");
}
