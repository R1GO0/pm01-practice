using System.Globalization;

namespace PM01;

// 17–20. Один текстовый элемент может занимать несколько char.
public static class StringTools
{
    private static IEnumerable<string> Letters(string text)
    {
        var it = StringInfo.GetTextElementEnumerator(text);
        while (it.MoveNext()) yield return it.GetTextElement();
    }

    public static string Reverse(string text) => string.Concat(Letters(text).Reverse());

    public static string Unique(string text)
    {
        var seen = new HashSet<string>();
        return string.Concat(Letters(text).Where(letter => seen.Add(letter)));
    }
}
