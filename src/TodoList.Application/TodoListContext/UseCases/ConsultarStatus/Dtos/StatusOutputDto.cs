namespace TodoList.Application.TodoListContext.UseCases.ConsultarStatus.Dtos;

public sealed class StatusOutputDto
{
    public int     Id         { get; set; }
    public string  Nome       { get; set; } = string.Empty;
    public string? Descricao  { get; set; }
    public int     TotalItens { get; set; }
}
