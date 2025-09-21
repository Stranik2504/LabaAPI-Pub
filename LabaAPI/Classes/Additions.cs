namespace LabaAPI.Classes;

public static class Additions
{
    public static void AddRange<TKey, TValue>(this IDictionary<TKey, TValue> dict, IDictionary<TKey, TValue> other)
    {
        foreach (var kvp in other)
        {
            dict[kvp.Key] = kvp.Value;
        }
    }

    public static string GetString<T, J>(this Dictionary<T, J> dct, T val) => dct.TryGetValue(val, out var res) ? res?.ToString() ?? string.Empty : string.Empty;
}