using MediatR;
using TodoList.Application.TodoListContext.Repositories;
using TodoList.Application.TodoListContext.UseCases.ConsultarStatus.Dtos;
using TodoList.Domain.TodoListContext.Entities;
using TodoList.Domain.TodoListContext.Specifications;
using TodoList.Domain.SharedContext.Specifications;

namespace TodoList.Application.TodoListContext.UseCases.ConsultarStatus;

public sealed class ConsultarStatusQueryHandler : IRequestHandler<ConsultarStatusQuery, StatusOutputDto?>
{
    private readonly IStatusRepository _statusRepository;

    public ConsultarStatusQueryHandler(IStatusRepository statusRepository)
        => _statusRepository = statusRepository;

    public async Task<StatusOutputDto?> Handle(ConsultarStatusQuery request, CancellationToken cancellationToken)
    {
        // Combina specs do Domain: filtra por Id + inclui a coleção de Itens
        var spec = new EntidadePorIdSpec<Status>(request.Id)
            .And(new StatusIncludeItensSpec());

        var status = (await _statusRepository.GetBySpecificationAsync(spec, cancellationToken))
            .FirstOrDefault();

        if (status is null)
            return null;

        return new StatusOutputDto
        {
            Id         = status.Id,
            Nome       = status.Nome,
            Descricao  = status.Descricao,
            TotalItens = status.Itens.Count,
        };
    }
}
