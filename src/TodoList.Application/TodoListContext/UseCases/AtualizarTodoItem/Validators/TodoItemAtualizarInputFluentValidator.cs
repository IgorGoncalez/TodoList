using FluentValidation;
using TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem.Validators;

public sealed class TodoItemAtualizarInputFluentValidator : AbstractValidator<TodoItemAtualizarInputDto>
{
    public TodoItemAtualizarInputFluentValidator()
    {
        RuleFor(x => x.IdStatus)
            .GreaterThan(0)
            .WithMessage(AtualizarTodoItemResultContext.StatusObrigatorio.Text)
            .WithState(_ => AtualizarTodoItemResultContext.StatusObrigatorio.Code);
    }
}
