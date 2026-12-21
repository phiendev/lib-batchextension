using Volo.Abp.DependencyInjection;

namespace Library.BatchExtension;

public interface IBatchJobService<TObject, TSupportObject, TResponse, TWorkItem>
    where TWorkItem : IndexWorkItem<TObject, TSupportObject, TResponse>, ITransientDependency
{
    Task InsertJob(IList<TObject> objects, int batchSize, string connectionString);

    Task ExecuteJob(
        IList<TObject> objects,
        TSupportObject supportObject,
        int batchSize,
        string connectionString);
}