using Volo.Abp.DependencyInjection;

namespace Library.BatchExtension;

public class IndexingBatchJob<TObject, TResponse, TWorkItem>
    where TWorkItem : IndexWorkItem<TResponse>, ITransientDependency
{
    private readonly IList<TWorkItem> _workItems;

    public IndexingBatchJob()
    {
        _workItems = new List<TWorkItem>();
    }

    public void Import(TObject obj, Func<Exception, bool> errorHandler)
    {
        _workItems.Add((TWorkItem)Activator.CreateInstance(typeof(TWorkItem), obj, errorHandler));
    }

    public async Task DoAsync(int? tenantId)
    {
        // ISSUE: variable of a compiler-generated type
        await Workflow.Concurrent(_workItems, (Func<TWorkItem, Task>)(async item =>
        {
            var result = await item.ExecuteAsync(tenantId);
            // ISSUE: reference to a compiler-generated field
            await HandledProcessResult(result);
        }), 4);
    }

    protected virtual Task HandledProcessResult(TResponse result)
    {
        return Task.CompletedTask;
    }
}