namespace Library.BatchExtension;

public static class CollectionExtensions
{
    public static List<T[]> Partitions<T>(this ICollection<T> source, int size)
    {
        var num = 0;
        var objArrayList = new List<T[]>();
        while (num * size < source.Count)
        {
            var array = source.Skip(size * num++).Take(size).ToArray();
            objArrayList.Add(array);
        }

        return objArrayList;
    }

    public static IEnumerable<TSource> DistinctBy<TSource, TKey>(
        this IEnumerable<TSource> source,
        Func<TSource, TKey> keySelector)
    {
        var seenKeys = new HashSet<TKey>();
        foreach (var source1 in source)
            if (seenKeys.Add(keySelector(source1)))
                yield return source1;
    }
}