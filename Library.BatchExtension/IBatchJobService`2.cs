using Volo.Abp.DependencyInjection;

namespace Library.BatchExtension;

public interface IBatchJobService<TResponse, TWorkItem> where TWorkItem : IndexWorkItem<TResponse>, ITransientDependency
{
    Task ExecuteJob(long numOfRecords, int batchSize, int? tenantId);
}