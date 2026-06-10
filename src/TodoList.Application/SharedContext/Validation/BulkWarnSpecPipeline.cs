using IT.Core.Result.Domain.Definitions;

namespace TodoList.Application.SharedContext.Validation;

public sealed class BulkWarnSpecPipeline<TItem>
{
    private readonly List<IBulkWarnSpec<TItem>> _specs = [];

    public BulkWarnSpecPipeline<TItem> Add(IBulkWarnSpec<TItem> spec)
    {
        _specs.Add(spec);
        return this;
    }

    public async Task<IReadOnlyDictionary<int, IReadOnlyList<Message>>> ExecuteAsync(
        IReadOnlyList<TItem> items,
        CancellationToken ct)
    {
        if (_specs.Count == 0)
            return new Dictionary<int, IReadOnlyList<Message>>();

        var results = await Task.WhenAll(_specs.Select(s => s.ValidateAllAsync(items, ct)));

        for (var specIdx = 0; specIdx < _specs.Count; specIdx++)
            foreach (var (itemIdx, _) in results[specIdx])
                _specs[specIdx].Apply(items[itemIdx]);

        var merged = new Dictionary<int, List<Message>>();
        foreach (var result in results)
        {
            foreach (var (i, msg) in result)
            {
                if (!merged.TryGetValue(i, out var list))
                    merged[i] = list = [];
                list.Add(msg);
            }
        }

        return merged.ToDictionary(kv => kv.Key, kv => (IReadOnlyList<Message>)kv.Value);
    }
}
