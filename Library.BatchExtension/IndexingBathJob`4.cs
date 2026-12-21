using Volo.Abp.DependencyInjection;

namespace Library.BatchExtension;

public class IndexingBathJob<TObject, TSupportObject, TResponse, TWorkItem>
    where TWorkItem : IndexWorkItem<TObject, TSupportObject, TResponse>, ITransientDependency
{
    private readonly IList<TWorkItem> _workItems;

    public IndexingBathJob()
    {
        _workItems = new List<TWorkItem>();
    }

    public void Import(IList<TObject> objects, Func<Exception, bool> errorHandler)
    {
        _workItems.Add((TWorkItem)Activator.CreateInstance(typeof(TWorkItem), objects, errorHandler));
    }

    public void Import(
        IList<TObject> objects,
        TSupportObject supportObj,
        Func<Exception, bool> errorHandler)
    {
        _workItems.Add((TWorkItem)Activator.CreateInstance(typeof(TWorkItem), objects, supportObj, errorHandler));
    }

    public async Task DoAsync(string connectionString = null)
    {
        // ISSUE: variable of a compiler-generated type
        await Workflow.Concurrent(_workItems, (Func<TWorkItem, Task>)(async item =>
        {
            var result = await item.ExecuteAsync(connectionString);
            // ISSUE: reference to a compiler-generated field
            await HandledProcessResult(result);
        }));
    }

    protected virtual Task HandledProcessResult(TResponse result)
    {
        return Task.CompletedTask;
    }
}