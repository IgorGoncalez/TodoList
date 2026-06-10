using FluentValidation;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Dtos;

namespace TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Validators;

public sealed class TodoItemInputFluentValidator : AbstractValidator<TodoItemInputDto>
{
    public TodoItemInputFluentValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
            .WithMessage(CriarTodoItemResultContext.NomeObrigatorio.Text)
            .WithState(_ => CriarTodoItemResultContext.NomeObrigatorio.Code);

        RuleFor(x => x.IdStatus)
            .GreaterThan(0)
            .WithMessage(CriarTodoItemResultContext.StatusObrigatorio.Text)
            .WithState(_ => CriarTodoItemResultContext.StatusObrigatorio.Code);
    }
}
