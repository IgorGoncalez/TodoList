using TodoList.Domain.SharedContext.Exceptions;

namespace TodoList.Domain.CadastroContext.Entities;

public sealed partial class Usuario
{
    public static class Erros
    {
        public static readonly DomainError NomeObrigatorio =
            new("USUARIO_NOME_OBRIGATORIO", "O nome do usuário é obrigatório.");
    }
}
