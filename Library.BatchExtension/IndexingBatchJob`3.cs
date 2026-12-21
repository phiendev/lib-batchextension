using Abp;

namespace Library.BatchExtension;

public class IndexingBatchJob<TObject, TResponse, TWorkItem> : AbpServiceBase where TWorkItem : IndexWorkItem<TResponse>
{
    private readonly IList<TWorkItem> _workItems;

    public IndexingBatchJob() => this._workItems = (IList<TWorkItem>) new List<TWorkItem>();

    public void Import(TObject obj, Func<Exception, bool> errorHandler)
    {
        this._workItems.Add((TWorkItem) Activator.CreateInstance(typeof (TWorkItem), (object) obj, (object) errorHandler));
    }

    public async Task DoAsync(int? tenantId)
    {
        // ISSUE: variable of a compiler-generated type
        await Workflow.Concurrent<TWorkItem>((IEnumerable<TWorkItem>) this._workItems, (Func<TWorkItem, Task>) (async item =>
        {
            TResponse result = await item.ExecuteAsync(tenantId);
            // ISSUE: reference to a compiler-generated field
            await this.HandledProcessResult(result);
        }), 4);
    }

    protected virtual Task HandledProcessResult(TResponse result) => Task.CompletedTask;
}