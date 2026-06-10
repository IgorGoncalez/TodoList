using IT.Core.Data.Domain.Queries;
using TodoList.Application.TodoListContext.Queries.Dtos;

namespace TodoList.Application.TodoListContext.Queries;

public interface ITodoItemQuery : IQuery<TodoItemQueryParamsDto, TodoItemOutputDto> { }
