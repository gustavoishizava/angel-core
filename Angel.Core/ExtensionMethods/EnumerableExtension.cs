namespace Angel.Core.ExtensionMethods;

public static class EnumerableExtension
{
    public static bool IsNullOrEmpty<T>(this IEnumerable<T> source) =>
        source is null || !source.Any();

    public static bool ContainsSingle<T>(this IEnumerable<T> source) =>
        source?.Count() == 1;

    public static bool ThereAreDuplicates<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector) =>
        source?.GroupBy(keySelector).Any(x => x.Count() > 1) ?? false;
}
