namespace TodoList.Application.TodoListContext.Queries.Dtos;

public sealed class TodoItemOutputDto
{
    public int     Id         { get; set; }
    public string  Nome       { get; set; } = string.Empty;
    public string? Descricao  { get; set; }
    public int     IdStatus   { get; set; }
    public string  NomeStatus { get; set; } = string.Empty;
}
