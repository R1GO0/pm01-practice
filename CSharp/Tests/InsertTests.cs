using Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class InsertTests
{
    [DataTestMethod]  // Каждая строка данных задаёт отдельный тест.
    [DataRow(0, "9 1 2 3")]
    [DataRow(1, "1 9 2 3")]
    [DataRow(2, "1 2 9 3")]
    [DataRow(3, "1 2 3 9")]
    public void ValidIndex(int index, string expected)
    {
        int[] a = { 1, 2, 3 };
        int[] b = ArrayTools.Insert(a, index, 9);
        Assert.AreEqual(expected, string.Join(" ", b));
        CollectionAssert.AreEqual(new int[] { 1, 2, 3 }, a);  // Проверяем, что исходный массив сохранился.
    }

    [DataTestMethod]
    [DataRow(-1)]  // Ниже допустимой границы.
    [DataRow(4)]  // Выше допустимой границы.
    public void InvalidIndex(int index)
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            ArrayTools.Insert(new int[] { 1, 2, 3 }, index, 9));
    }

    [TestMethod]
    public void Empty()
    {
        CollectionAssert.AreEqual(new int[] { 9 }, ArrayTools.Insert(Array.Empty<int>(), 0, 9));  // Вставляем первый элемент.
    }

    [TestMethod]
    public void Missing()
    {
        Assert.ThrowsException<ArgumentNullException>(() => ArrayTools.Insert(null!, 0, 9));  // Проверяем отказ при отсутствии массива.
    }

    [DataTestMethod]
    [DataRow(int.MinValue)]  // Минимальное целое число.
    [DataRow(int.MaxValue)]  // Максимальное целое число.
    [DataRow(0)]
    public void Values(int x)
    {
        CollectionAssert.AreEqual(new int[] { 0, x, 0 }, ArrayTools.Insert(new int[] { 0, 0 }, 1, x));
    }
}
