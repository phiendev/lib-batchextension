# Library.BatchExtension

An ABP module library for splitting work into batches and executing batch work items concurrently.

## Features

- `BatchExtensionModule` registers the library services into an ABP application
- `IBatchJobService<TResponse, TWorkItem>` executes a range of records in batches (`long` record count + `BatchSize` offsets)
- `IBatchJobService<TObject, TSupportObject, TResponse, TWorkItem>` inserts/executes a list of objects in batches with an optional support object
- `IndexWorkItem` base classes for implementing custom batch work items
- Concurrency helper built on `System.Threading.Tasks.Dataflow`
- Partitioning helpers: `CollectionExtensions.Partitions`, `LongExtensions.Partitions`, `CollectionExtensions.DistinctBy`

## Requirements

- .NET 6.0 or later

## Dependencies

- `Abp` 7.3.0

## Usage

1. Reference the library and depend on `BatchExtensionModule` in your ABP module:

```csharp
using Library.BatchExtension;

[DependsOn(typeof(BatchExtensionModule))]
public class MyAppModule : AbpModule
{
}
```

2. Implement a batch work item:

```csharp
using Library.BatchExtension;

public class MyWorkItem : IndexWorkItem<MyResponse>
{
    public MyWorkItem(BatchSize batch, Func<Exception, bool> errorHandler)
        : base(batch, errorHandler)
    {
    }

    public override async Task<MyResponse> ExecuteAsync(int? tenantId)
    {
        // _object.Offset and _object.Limit describe the current batch
        return await ProcessBatchAsync(_object.Offset, _object.Limit, tenantId);
    }
}
```

3. Inject a batch job service and run it:

```csharp
public class MyService
{
    private readonly IBatchJobService<MyResponse, MyWorkItem> _batchJobService;

    public MyService(IBatchJobService<MyResponse, MyWorkItem> batchJobService)
    {
        _batchJobService = batchJobService;
    }

    public Task RunAsync(long totalRecords, int? tenantId)
    {
        return _batchJobService.ExecuteJob(totalRecords, batchSize: 100, tenantId);
    }
}
```

For list-based jobs, implement `IndexWorkItem<TObject, TSupportObject, TResponse>` and use `IBatchJobService<TObject, TSupportObject, TResponse, TWorkItem>` with `InsertJob` or `ExecuteJob`.

## Notes

- `BatchExtensionModule` registers the assembly by convention and registers `IBatchJobService<,>` and `IBatchJobService<,,,>` as transient services through `IocManager`.
- `IndexingBatchJob` processes work items concurrently with a maximum degree of parallelism of 4 (`Workflow.Concurrent`).
- `IndexingBathJob` uses `Workflow.Concurrent` with the default `threshold = -1` (no concurrency limit). Override or pass a threshold via `Workflow.Concurrent` if you need to cap it.
- Work items are created with `Activator.CreateInstance`, so custom work items must expose the matching constructors: `(TObject, Func<Exception, bool>)` or `(IList<TObject>, TSupportObject, Func<Exception, bool>)`.
- `IndexingBatchJob` / `IndexingBathJob` derive from `AbpServiceBase` and expose `protected virtual HandledProcessResult(TResponse)` for handling results.
- The default error handler logs the exception to the console and returns `true`.

## Build

```bash
dotnet build Library.BatchExtension/Library.BatchExtension.csproj
```
