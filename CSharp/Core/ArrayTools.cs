namespace Core;

public static class ArrayTools
{
    public static int[] Insert(int[] source, int index, int value)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (index < 0 || index > source.Length)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс должен быть от 0 до длины массива.");

        int[] result = new int[source.Length + 1];
        for (int i = 0; i < index; i++)
            result[i] = source[i];

        result[index] = value;
        for (int i = index; i < source.Length; i++)
            result[i + 1] = source[i];

        return result;
    }
}
