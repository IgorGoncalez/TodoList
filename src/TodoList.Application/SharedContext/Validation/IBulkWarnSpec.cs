namespace TodoList.Application.SharedContext.Validation;

public interface IBulkWarnSpec<TItem> : IBulkSpec<TItem>
{
    void Apply(TItem item);
}
