using Abp.Dependency;

namespace Library.BatchExtension;

public interface IBatchJobService<TObject, TSupportObject, TResponse, TWorkItem> : 
    ITransientDependency
    where TWorkItem : IndexWorkItem<TObject, TSupportObject, TResponse>
{
    Task InsertJob(IList<TObject> objects, int batchSize, string connectionString);

    Task ExecuteJob(
        IList<TObject> objects,
        TSupportObject supportObject,
        int batchSize,
        string connectionString);
}