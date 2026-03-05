namespace ECommerce.Core.Extensions;

public static class EnumerableExtensions
{
    public static bool IsNullOrEmpty<T>(this T[] array)
        => array == null || array.Length == 0;

    public static bool IsNullOrEmpty<T>(this IEnumerable<T> enumerable)
        => enumerable == null || enumerable.Any();
}
