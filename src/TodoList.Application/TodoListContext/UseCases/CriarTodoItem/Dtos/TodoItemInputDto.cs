namespace TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Dtos;

public sealed class TodoItemInputDto
{
    public required string Nome      { get; set; }
    public string?         Descricao { get; set; }
    public required int    IdStatus  { get; set; }
}
