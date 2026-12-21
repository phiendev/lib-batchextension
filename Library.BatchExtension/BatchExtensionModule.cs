using Abp.Dependency;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace Library.BatchExtension;

public class BatchExtensionModule : AbpModule
{
    public override void Initialize()
    {
        this.IocManager.RegisterAssemblyByConvention(typeof (BatchExtensionModule).GetAssembly());
        this.IocManager.Register(typeof (IBatchJobService<,>), typeof (BatchJobService<,>), DependencyLifeStyle.Transient);
        this.IocManager.Register(typeof (IBatchJobService<,,,>), typeof (BatchJobService<,,,>), DependencyLifeStyle.Transient);
    }
}