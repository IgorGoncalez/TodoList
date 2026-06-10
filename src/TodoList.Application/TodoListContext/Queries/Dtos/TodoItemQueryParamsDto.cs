namespace TodoList.Application.TodoListContext.Queries.Dtos;

public sealed class TodoItemQueryParamsDto
{
    public string? Nome     { get; set; }
    public int?    IdStatus { get; set; }
}
