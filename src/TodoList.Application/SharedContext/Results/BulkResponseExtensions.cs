using IT.Core.Result.Domain.Definitions;

namespace TodoList.Application.SharedContext.Results;

public static class BulkResponseExtensions
{
    public static BulkResponse<T> AddSummary<T>(this BulkResponse<T> response, string successMessage)
    {
        AddGrouped(response, MessageType.Error,   item => item.Errors);
        AddGrouped(response, MessageType.Warning, item => item.Warnings);

        if (response.TotalSaved > 0)
            response.AddSuccess(successMessage);

        return response;
    }

    private static void AddGrouped<T>(
        BulkResponse<T> response,
        MessageType type,
        Func<BulkItemResponse<T>, IReadOnlyList<Message>> selector)
    {
        var groups = response.Items
            .SelectMany(item => selector(item).Select(msg => (item.Line, Msg: msg)))
            .GroupBy(x => x.Msg.Code?.ToString() ?? x.Msg.Text)
            .Select(g => new
            {
                Original = g.First().Msg,
                Lines    = g.Select(x => x.Line).ToList(),
            });

        foreach (var group in groups)
        {
            var text = $"{group.Original.Text} (Linhas: {string.Join(", ", group.Lines)})";
            response.Messages.Add(new Message(text, type, group.Original.Code));
        }
    }
}
