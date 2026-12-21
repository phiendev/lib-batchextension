using Abp;

namespace Library.BatchExtension;

public class IndexingBathJob<TObject, TSupportObject, TResponse, TWorkItem> : AbpServiceBase where TWorkItem : IndexWorkItem<TObject, TSupportObject, TResponse>
{
    private readonly IList<TWorkItem> _workItems;

    public IndexingBathJob() => this._workItems = (IList<TWorkItem>) new List<TWorkItem>();

    public void Import(IList<TObject> objects, Func<Exception, bool> errorHandler)
    {
        this._workItems.Add((TWorkItem) Activator.CreateInstance(typeof (TWorkItem), (object) objects, (object) errorHandler));
    }

    public void Import(
        IList<TObject> objects,
        TSupportObject supportObj,
        Func<Exception, bool> errorHandler)
    {
        this._workItems.Add((TWorkItem) Activator.CreateInstance(typeof (TWorkItem), (object) objects, (object) supportObj, (object) errorHandler));
    }

    public async Task DoAsync(string connectionString = null)
    {
        // ISSUE: variable of a compiler-generated type
        await Workflow.Concurrent<TWorkItem>((IEnumerable<TWorkItem>) this._workItems, (Func<TWorkItem, Task>) (async item =>
        {
            TResponse result = await item.ExecuteAsync(connectionString);
            // ISSUE: reference to a compiler-generated field
            await this.HandledProcessResult(result);
        }));
    }

    protected virtual Task HandledProcessResult(TResponse result) => Task.CompletedTask;
}