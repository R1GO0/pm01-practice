namespace Core;

public static class ArrayTools
{
    public static int[] Insert(int[] source, int index, int value)
    {
        ArgumentNullException.ThrowIfNull(source);  // Отсутствие массива отличается от массива нулевой длины.
        if (index < 0 || index > source.Length)  // Индекс, равный длине, разрешает добавление в конец.
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс должен быть от 0 до длины массива.");

        int[] result = new int[source.Length + 1];  // Нужна ещё одна ячейка.
        for (int i = 0; i < index; i++)
            result[i] = source[i];  // Левая часть остаётся на месте.

        result[index] = value;  // Заполняем указанную позицию.
        for (int i = index; i < source.Length; i++)
            result[i + 1] = source[i];  // Сдвигаем правую часть на одну позицию вправо.

        return result;  // Исходный массив не изменяется.
    }
}
