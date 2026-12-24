using Microsoft.VisualStudio.TestTools.UnitTesting;
using PM01;

namespace PracticeTests;

[TestClass]
public class FunctionTests
{
    [DataTestMethod]
    [DataRow(5.0, 24.0)]
    [DataRow(-1.5, -0.8320502943378437)]
    [DataRow(0.0, 1.0)]
    [DataRow(-10.0, -0.9950371902099892)]
    [DataRow(10.0, 99.0)]
    [DataRow(-0.001, -0.000999999500000375)]
    [DataRow(0.001, -0.999999)]
    public void ValueInsideDomain(double x, double expected)
    {
        double actual = Function.F(x);
        Assert.AreEqual(expected, actual, 1e-10);
    }

    [DataTestMethod]
    [DataRow(-10.001)]
    [DataRow(10.001)]
    [DataRow(-25.0)]
    [DataRow(124.0)]
    [DataRow(double.NaN)]
    public void OutsideDomain(double x)
    {
        var ex = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Function.F(x));
        StringAssert.Contains(ex.Message, "Функция не определена.");
    }
}

[TestClass]
public class PracticeTests
{
    [TestMethod]
    public void RightTriangle()
    {
        var (s, p) = Triangles.TwoSides(3, 4, 90);
        Assert.AreEqual(6, s, 1e-10);
        Assert.AreEqual(12, p, 1e-10);
    }

    [TestMethod]
    public void Equilateral()
    {
        var (s, p) = Triangles.TwoAngles(6, 60, 60);
        Assert.AreEqual(9 * Math.Sqrt(3), s, 1e-10);
        Assert.AreEqual(18, p, 1e-10);
        Assert.ThrowsException<ArgumentException>(() => Triangles.TwoAngles(3, 90, 90));
        Assert.ThrowsException<ArgumentException>(() => Triangles.TwoSides(3, 4, 0));
    }

    [TestMethod]
    public void Average()
    {
        Assert.AreEqual(4.5, Multiples.Average([3, 4, 6], 3));
        Assert.AreEqual(0, Multiples.Average([1, 5], 2));
        Assert.AreEqual(0, Multiples.Average([], 5));
        Assert.AreEqual(2, Multiples.Average([-3, 0, 9], -3));
        Assert.AreEqual((double)int.MinValue, Multiples.Average([int.MinValue], -1));
        Assert.ThrowsException<ArgumentException>(() => Multiples.Average([3], 0));
    }

    [TestMethod]
    public void FileRows()
    {
        var (b, l, v) = Cylinders.Calculate(2, 3);
        Assert.AreEqual(4 * Math.PI, b, 1e-10);
        Assert.AreEqual(12 * Math.PI, l, 1e-10);
        Assert.AreEqual(12 * Math.PI, v, 1e-10);
        var lines = Cylinders.Report(["-1 0", "abc", "1,5 4"]).ToArray();
        StringAssert.Contains(lines[0], "r > 0");
        StringAssert.Contains(lines[1], "через пробел");
        StringAssert.Contains(lines[2], "V = ");
        StringAssert.Contains(Cylinders.Report([]).Single(), "пуст");
    }

    [TestMethod]
    public void Text()
    {
        Assert.AreEqual("нанаб", StringTools.Reverse("банан"));
        Assert.AreEqual("бан", StringTools.Unique("банан"));
        Assert.AreEqual("Аа ", StringTools.Unique("Аа Аа"));
        Assert.AreEqual("б😀а", StringTools.Reverse("а😀б"));
        Assert.AreEqual("", StringTools.Unique(""));
    }

    [DataTestMethod]
    [DataRow(3.0, 4.0, 5.0, 6.0)]
    [DataRow(6.0, 3.0, 7.0, 8.94427190999916)]
    [DataRow(3.2, 6.0, 4.8, 7.649836599562111)]
    public void ValidSides(double a, double b, double c, double expected)
        => Assert.AreEqual(expected, Triangles.Heron(a, b, c), 1e-10);

    [DataTestMethod]
    [DataRow(6, -3, 0, "Данные")]
    [DataRow(3, 4, 12, "a + b")]
    [DataRow(3, 12, 4, "a + c")]
    [DataRow(12, 3, 4, "b + c")]
    [DataRow(3, 4, 7, "a + b")]
    public void InvalidSides(int a, int b, int c, string reason)
    {
        var error = Assert.ThrowsException<ArgumentException>(() => Triangles.Heron(a, b, c));
        StringAssert.Contains(error.Message, reason);
    }

    [DataTestMethod]
    [DataRow(1.7, 0.001, 15)]
    [DataRow(1.7, 0.000001, 32)]
    [DataRow(1.0, 0.001, 2)]
    public void Series(double x, double epsilon, int terms)
    {
        var r = LogSeries.Calculate(x, epsilon);
        Assert.AreEqual(terms, r.Count);
        Assert.AreEqual(Math.Log(x), r.Sum, epsilon);
    }

    [TestMethod]
    public void SeriesEdges()
    {
        foreach (double x in new[] { 2.0, 2.1, 16, 100000 })
            Assert.AreEqual(Math.Log(x), LogSeries.Calculate(x, 1e-6).Sum, 1e-6);
        Assert.ThrowsException<ArgumentException>(() => LogSeries.Calculate(-0.45, 0.01));
        foreach (double eps in new[] { 0.0, 1, 1.5, double.NaN })
            Assert.ThrowsException<ArgumentException>(() => LogSeries.Calculate(1.7, eps));
    }
}
