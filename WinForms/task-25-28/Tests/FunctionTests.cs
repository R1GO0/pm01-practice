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
