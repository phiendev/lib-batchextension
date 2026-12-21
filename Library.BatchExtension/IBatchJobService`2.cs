namespace Library.BatchExtension;

public interface IBatchJobService<TResponse, TWorkItem> where TWorkItem : IndexWorkItem<TResponse>
{
    Task ExecuteJob(long numOfRecords, int batchSize, int? tenantId);
}