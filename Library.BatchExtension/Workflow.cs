using System.Threading.Tasks.Dataflow;

namespace Library.BatchExtension;

public static class Workflow
{
    public static Task Concurrent<T>(
        IEnumerable<T> items,
        Func<T, Task> fn,
        int threshold = -1,
        TaskScheduler scheduler = null)
    {
        ExecutionDataflowBlockOptions dataflowBlockOptions = new ExecutionDataflowBlockOptions()
        {
            MaxDegreeOfParallelism = threshold
        };
        if (scheduler != null)
            dataflowBlockOptions.TaskScheduler = scheduler;
        ActionBlock<T> actionBlock = new ActionBlock<T>(fn, dataflowBlockOptions);
        foreach (T obj in items)
            actionBlock.Post(obj);
        actionBlock.Complete();
        return actionBlock.Completion;
    }
}