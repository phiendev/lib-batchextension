using Volo.Abp.DependencyInjection;

namespace Library.BatchExtension;

public class IndexWorkItem<TResponse> : ITransientDependency
{
    protected readonly BatchSize _object;

    private Func<Exception, bool> ErrorHandler { get; set; }

    public IndexWorkItem(BatchSize obj, Func<Exception, bool> errorHandler)
    {
        this._object = obj;
        this.ErrorHandler = errorHandler;
    }

    public virtual Task<TResponse> ExecuteAsync(int? tenantId)
    {
        return Task.FromResult<TResponse>(default (TResponse));
    }
}