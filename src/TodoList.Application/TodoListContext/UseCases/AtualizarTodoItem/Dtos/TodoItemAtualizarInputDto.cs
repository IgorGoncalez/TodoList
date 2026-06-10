using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem.Dtos;

public sealed class TodoItemAtualizarInputDto
{
    public required int    Id        { get; set; }
    public string?         Descricao { get; set; }
    public required int    IdStatus  { get; set; }

    public bool HasChanges(TodoItem entity) =>
        entity.Descricao != Descricao || entity.IdStatus != IdStatus;

    public void Apply(TodoItem entity, int idUsuario)
    {
        entity.AtualizarDescricao(Descricao, idUsuario);
        entity.AtualizarStatus(IdStatus, idUsuario);
    }
}
