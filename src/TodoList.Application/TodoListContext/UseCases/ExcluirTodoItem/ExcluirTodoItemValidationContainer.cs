using FluentValidation;
using IT.Core.DependencyInjection.Domain.Containers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TodoList.Application.SharedContext.Validation;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem.Dtos;
using TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem.Validators;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem;

public class ExcluirTodoItemValidationContainer : IBaseContainer
{
    public void AddServices(IServiceCollection services, IConfiguration? configuration = null)
    {
        services.AddScoped<IValidator<TodoItemExcluirInputDto>, TodoItemExcluirInputFluentValidator>();

        services.AddScoped<BulkValidator<TodoItemExcluirInputDto>>(sp =>
        {
            var errorPipeline = new BulkSpecPipeline<TodoItemExcluirInputDto>()
                .Add(new FkExistsBulkSpec<TodoItemExcluirInputDto, TodoItem>(
                    sp.GetRequiredService<ITodoItemRepository>(),
                    dto => dto.Id,
                    ExcluirTodoItemResultContext.TodoItemNaoEncontrado,
                    nameof(TodoItemExcluirInputDto.Id)));

            var warnPipeline = new BulkWarnSpecPipeline<TodoItemExcluirInputDto>();

            return new BulkValidator<TodoItemExcluirInputDto>(
                sp.GetRequiredService<IValidator<TodoItemExcluirInputDto>>(),
                errorPipeline,
                warnPipeline);
        });
    }
}
