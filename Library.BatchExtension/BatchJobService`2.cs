using Library.BatchExtension.Extensions;
using Volo.Abp.DependencyInjection;

namespace Library.BatchExtension;

public class BatchJobService<TResponse, TWorkItem> : IBatchJobService<TResponse, TWorkItem>, ITransientDependency
    where TWorkItem : IndexWorkItem<TResponse>
{
    public async Task ExecuteJob(long numOfRecords, int batchSize, int? tenantId)
    {
        var indexingBatchJob = new IndexingBatchJob<BatchSize, TResponse, TWorkItem>();
        foreach (var partition in numOfRecords.Partitions(batchSize))
            indexingBatchJob.Import(partition, ex =>
            {
                Console.WriteLine(ex);
                return true;
            });
        await indexingBatchJob.DoAsync(tenantId);
    }
}