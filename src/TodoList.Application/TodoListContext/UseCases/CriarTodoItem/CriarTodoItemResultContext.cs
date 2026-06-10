using IT.Core.Result.Domain.Definitions;
using TodoList.Application.SharedContext.Results;

namespace TodoList.Application.TodoListContext.UseCases.CriarTodoItem;

public static class CriarTodoItemResultContext
{
    private const string Ctx = "TODOITEM_CRIAR";

    public static readonly ResultEntry NomeObrigatorio = new(
        new Code(Ctx, "NOME_OBRIGATORIO"),
        "O nome do todo item não foi informado.");

    public static readonly ResultEntry StatusObrigatorio = new(
        new Code(Ctx, "STATUS_OBRIGATORIO"),
        "O status do todo item não foi informado.");

    public static readonly ResultEntry NomeDuplicadoNaLista = new(
        new Code(Ctx, "NOME_DUPLICADO_NA_LISTA"),
        "Existem itens com o mesmo nome na lista enviada.");

    public static readonly ResultEntry NomeJaCadastrado = new(
        new Code(Ctx, "NOME_JA_CADASTRADO"),
        "Já existe um todo item cadastrado com o nome informado.");

    public static readonly ResultEntry StatusInvalido = new(
        new Code(Ctx, "STATUS_INVALIDO"),
        "O status informado não existe.");
}
