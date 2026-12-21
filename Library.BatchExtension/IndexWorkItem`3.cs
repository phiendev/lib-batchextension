using Volo.Abp.DependencyInjection;

namespace Library.BatchExtension;

public class IndexWorkItem<TObject, TSupportObject, TResponse> : ITransientDependency
{
    protected readonly IList<TObject> _objects;
    protected readonly TSupportObject _supportObject;

    private Func<Exception, bool> ErrorHandler { get; set; }

    public IndexWorkItem(IList<TObject> objects, Func<Exception, bool> errorHandler)
    {
        this._objects = objects;
        this.ErrorHandler = errorHandler;
    }

    public IndexWorkItem(
        IList<TObject> objects,
        TSupportObject supportObjects,
        Func<Exception, bool> errorHandler)
    {
        this._supportObject = supportObjects;
        this._objects = objects;
        this.ErrorHandler = errorHandler;
    }

    public virtual Task<TResponse> ExecuteAsync(string connectionString)
    {
        Console.WriteLine(connectionString);
        return Task.FromResult<TResponse>(default (TResponse));
    }
}