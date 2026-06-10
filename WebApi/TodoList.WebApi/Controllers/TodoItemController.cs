using IT.Core.Data.Domain.Configurations;
using IT.Core.Data.Domain.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TodoList.Application.SharedContext.Results;
using TodoList.Application.TodoListContext.Queries.Dtos;
using TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem;
using TodoList.Application.TodoListContext.UseCases.AtualizarTodoItem.Dtos;
using TodoList.Application.TodoListContext.UseCases.ConsultarTodoItem;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem;
using TodoList.Application.TodoListContext.UseCases.CriarTodoItem.Dtos;
using TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem;
using TodoList.Application.TodoListContext.UseCases.ExcluirTodoItem.Dtos;
using TodoList.Application.TodoListContext.UseCases.ListarTodoItem;

namespace TodoList.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TodoItemController : ControllerBase
{
    private readonly ISender _sender;

    public TodoItemController(ISender sender)
        => _sender = sender;

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoItemOutputDto>> Consultar(int id, CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(new ConsultarTodoItemQuery(id), cancellationToken);

        if (resultado is null)
            return NotFound();

        return Ok(resultado);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TodoItemOutputDto>>> Listar(
        [FromQuery] TodoItemQueryParamsDto? filtro,
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        [FromQuery] IList<SortOptions>? sort,
        CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(new ListarTodoItemQuery(filtro, page, pageSize, sort), cancellationToken);
        return Ok(resultado);
    }

    [HttpPost]
    public async Task<ActionResult<BulkResponse<TodoItemInputDto>>> Criar(
        [FromBody] CriarTodoItemCommand command,
        CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(command, cancellationToken);
        return Ok(resultado);
    }

    [HttpPut]
    public async Task<ActionResult<BulkResponse<TodoItemAtualizarInputDto>>> Atualizar(
        [FromBody] AtualizarTodoItemCommand command,
        CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(command, cancellationToken);
        return Ok(resultado);
    }

    [HttpDelete]
    public async Task<ActionResult<BulkResponse<TodoItemExcluirInputDto>>> Excluir(
        [FromBody] ExcluirTodoItemCommand command,
        CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(command, cancellationToken);
        return Ok(resultado);
    }
}
