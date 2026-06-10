using FluentValidation;
using TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem.Validators;

public sealed class TodoItemExcluirInputFluentValidator : AbstractValidator<TodoItemExcluirInputDto> { }
