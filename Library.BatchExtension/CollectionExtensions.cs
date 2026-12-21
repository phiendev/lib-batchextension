namespace Library.BatchExtension;

public static class CollectionExtensions
{
    public static List<T[]> Partitions<T>(this ICollection<T> source, int size)
    {
        int num = 0;
        List<T[]> objArrayList = new List<T[]>();
        while (num * size < source.Count)
        {
            T[] array = source.Skip<T>(size * num++).Take<T>(size).ToArray<T>();
            objArrayList.Add(array);
        }
        return objArrayList;
    }

    public static IEnumerable<TSource> DistinctBy<TSource, TKey>(
        this IEnumerable<TSource> source,
        Func<TSource, TKey> keySelector)
    {
        HashSet<TKey> seenKeys = new HashSet<TKey>();
        foreach (TSource source1 in source)
        {
            if (seenKeys.Add(keySelector(source1)))
                yield return source1;
        }
    }
}