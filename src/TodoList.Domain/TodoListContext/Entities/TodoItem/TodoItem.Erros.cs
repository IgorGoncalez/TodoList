using TodoList.Domain.SharedContext.Exceptions;

namespace TodoList.Domain.TodoListContext.Entities;

public sealed partial class TodoItem
{
    public static class Erros
    {
        public static readonly DomainError NomeObrigatorio =
            new("TODOITEM_NOME_OBRIGATORIO", "O nome do todo item é obrigatório.");

        public static readonly DomainError StatusObrigatorio =
            new("TODOITEM_STATUS_OBRIGATORIO", "O status do todo item é obrigatório.");
    }
}
