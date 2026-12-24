namespace PM01;

public static class Multiples
{
    /// <summary>Вычисляет среднее арифметическое элементов, кратных k.</summary>
    /// <param name="values">Одномерный массив целых чисел int, в том числе пустой.</param>
    /// <param name="k">Целый делитель, отличный от нуля.</param>
    /// <returns>Число double. При отсутствии кратных возвращается 0.</returns>
    /// <exception cref="ArgumentException">Делитель равен нулю или массив не передан.</exception>
    public static double Average(int[] values, int k)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (k == 0) throw new ArgumentException("Делитель k не может быть нулём.");
        long sum = 0;
        int count = 0;
        foreach (int value in values)
        {
            if ((long)value % k != 0) continue;
            sum += value;
            count++;
        }
        return count == 0 ? 0 : (double)sum / count;
    }
}
