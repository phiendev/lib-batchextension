using Abp.Dependency;

namespace Library.BatchExtension;

public class BatchJobService<TObject, TSupportObject, TResponse, TWorkItem> : 
    IBatchJobService<TObject, TSupportObject, TResponse, TWorkItem>,
    ITransientDependency
    where TWorkItem : IndexWorkItem<TObject, TSupportObject, TResponse>
{
    public async Task InsertJob(IList<TObject> objects, int batchSize, string connectionString)
    {
        IndexingBathJob<TObject, TSupportObject, TResponse, TWorkItem> indexingBathJob = new IndexingBathJob<TObject, TSupportObject, TResponse, TWorkItem>();
        foreach (TObject[] partition in objects.Partitions<TObject>(batchSize))
            indexingBathJob.Import((IList<TObject>) partition, (Func<Exception, bool>) (ex =>
            {
                Console.WriteLine((object) ex);
                return true;
            }));
        await indexingBathJob.DoAsync(connectionString);
    }

    public async Task ExecuteJob(
        IList<TObject> objects,
        TSupportObject supportObject,
        int batchSize,
        string connectionString)
    {
        IndexingBathJob<TObject, TSupportObject, TResponse, TWorkItem> indexingBathJob = new IndexingBathJob<TObject, TSupportObject, TResponse, TWorkItem>();
        foreach (TObject[] partition in objects.Partitions<TObject>(batchSize))
            indexingBathJob.Import((IList<TObject>) partition, supportObject, (Func<Exception, bool>) (ex =>
            {
                Console.WriteLine((object) ex);
                return true;
            }));
        await indexingBathJob.DoAsync(connectionString);
    }
}