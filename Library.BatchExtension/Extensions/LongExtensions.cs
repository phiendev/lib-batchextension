namespace Library.BatchExtension.Extensions;

public static class LongExtensions
{
    public static List<BatchSize> Partitions(this long numOfRecords, int batchSize)
    {
        List<BatchSize> batchSizeList = new List<BatchSize>();
        for (int index = 0; (long) index < numOfRecords; index += batchSize)
            batchSizeList.Add(new BatchSize()
            {
                Offset = index,
                Limit = batchSize
            });
        return batchSizeList;
    }
}