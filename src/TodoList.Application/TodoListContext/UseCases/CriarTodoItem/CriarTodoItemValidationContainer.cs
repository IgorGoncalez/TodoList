using FluentValidation;
using IT.Core.DependencyInjection.Domain.Containers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TodoList.Application.SharedContext.Validation;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Dtos;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Specs;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Validators;
using TodoList.Domain.TodoListContext.Entities;

namespace TodoList.Application.TodoListContext.UseCases.CriarTodoItem;

public class CriarTodoItemValidationContainer : IBaseContainer
{
    public void AddServices(IServiceCollection services, IConfiguration? configuration = null)
    {
        services.AddScoped<IValidator<TodoItemInputDto>, TodoItemInputFluentValidator>();
        services.AddScoped<NomeUnicoBulkSpec>();

        services.AddScoped<BulkValidator<TodoItemInputDto>>(sp =>
        {
            var errorPipeline = new BulkSpecPipeline<TodoItemInputDto>()
                .Add(new DuplicateBulkSpec<TodoItemInputDto, string>(
                    dto => dto.Nome,
                    CriarTodoItemResultContext.NomeDuplicadoNaLista,
                    nameof(TodoItemInputDto.Nome)))
                .Add(sp.GetRequiredService<NomeUnicoBulkSpec>())
                .Add(new FkExistsBulkSpec<TodoItemInputDto, Status>(
                    sp.GetRequiredService<IStatusRepository>(),
                    dto => dto.IdStatus,
                    CriarTodoItemResultContext.StatusInvalido,
                    nameof(TodoItemInputDto.IdStatus)));

            var warnPipeline = new BulkWarnSpecPipeline<TodoItemInputDto>();

            return new BulkValidator<TodoItemInputDto>(
                sp.GetRequiredService<IValidator<TodoItemInputDto>>(),
                errorPipeline,
                warnPipeline);
        });
    }
}
