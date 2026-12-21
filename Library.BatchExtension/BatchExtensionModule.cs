using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace Library.BatchExtension;

public class BatchExtensionModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAssembly(typeof(BatchExtensionModule).Assembly);
        context.Services.AddTransient(typeof(IBatchJobService<,>), typeof(BatchJobService<,>));
        context.Services.AddTransient(typeof(IBatchJobService<,,,>), typeof(BatchJobService<,,,>));
    }
}