using Library.BatchExtension.Extensions;

namespace Library.BatchExtension;

public class BatchJobService<TResponse, TWorkItem> : IBatchJobService<TResponse, TWorkItem> where TWorkItem : IndexWorkItem<TResponse>
{
    public async Task ExecuteJob(long numOfRecords, int batchSize, int? tenantId)
    {
        IndexingBatchJob<BatchSize, TResponse, TWorkItem> indexingBatchJob = new IndexingBatchJob<BatchSize, TResponse, TWorkItem>();
        foreach (BatchSize partition in numOfRecords.Partitions(batchSize))
            indexingBatchJob.Import(partition, (Func<Exception, bool>) (ex =>
            {
                Console.WriteLine((object) ex);
                return true;
            }));
        await indexingBatchJob.DoAsync(tenantId);
    }
}