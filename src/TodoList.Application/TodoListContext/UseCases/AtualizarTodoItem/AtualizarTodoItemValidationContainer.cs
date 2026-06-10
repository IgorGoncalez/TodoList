using FluentValidation;
using IT.Core.DependencyInjection.Domain.Containers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TodoList.Application.SharedContext.Validation;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem.Dtos;
using TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem.Validators;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem;

public class AtualizarTodoItemValidationContainer : IBaseContainer
{
    public void AddServices(IServiceCollection services, IConfiguration? configuration = null)
    {
        services.AddScoped<IValidator<TodoItemAtualizarInputDto>, TodoItemAtualizarInputFluentValidator>();

        services.AddScoped<BulkValidator<TodoItemAtualizarInputDto>>(sp =>
        {
            var errorPipeline = new BulkSpecPipeline<TodoItemAtualizarInputDto>()
                .Add(new FkExistsBulkSpec<TodoItemAtualizarInputDto, TodoItem>(
                    sp.GetRequiredService<ITodoItemRepository>(),
                    dto => dto.Id,
                    AtualizarTodoItemResultContext.TodoItemNaoEncontrado,
                    nameof(TodoItemAtualizarInputDto.Id)))
                .Add(new FkExistsBulkSpec<TodoItemAtualizarInputDto, Status>(
                    sp.GetRequiredService<IStatusRepository>(),
                    dto => dto.IdStatus,
                    AtualizarTodoItemResultContext.StatusInvalido,
                    nameof(TodoItemAtualizarInputDto.IdStatus)));

            var warnPipeline = new BulkWarnSpecPipeline<TodoItemAtualizarInputDto>();

            return new BulkValidator<TodoItemAtualizarInputDto>(
                sp.GetRequiredService<IValidator<TodoItemAtualizarInputDto>>(),
                errorPipeline,
                warnPipeline);
        });
    }
}
