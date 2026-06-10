using TodoList.Domain.SharedContext.Exceptions;

namespace TodoList.Domain.TodoListContext.Entities;

public sealed partial class Status
{
    public static class Erros
    {
        public static readonly DomainError NomeObrigatorio =
            new("STATUS_NOME_OBRIGATORIO", "O nome do status é obrigatório.");
    }
}
