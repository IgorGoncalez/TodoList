using IT.Core.Data.Domain.Configurations;
using IT.Core.Data.Domain.Queries;
using IT.Core.Data.Domain.Results;

namespace TodoList.Application.SharedContext.Queries;

public sealed class ListarPipeline<TParams, TOutput>
    where TParams : class
    where TOutput : class
{
    private readonly IQuery<TParams, TOutput> _query;

    public ListarPipeline(IQuery<TParams, TOutput> query) => _query = query;

    public Task<PagedResult<TOutput>> ExecuteAsync(
        TParams?            parameters,
        int?                page,
        int?                pageSize,
        IList<SortOptions>? sort,
        CancellationToken   cancellationToken)
        => _query.ExecutePagedAsync(parameters, page, pageSize, sort, cancellationToken);
}
