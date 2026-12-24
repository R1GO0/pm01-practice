namespace PM01;

public static class Function
{
    public static double F(double x)
    {
        if (!double.IsFinite(x) || x < -10 || x > 10)
            throw new ArgumentOutOfRangeException(nameof(x), "Функция не определена.");
        if (x > 0) return x * x - 1;
        if (x == 0) return 1;
        return x / Math.Sqrt(x * x + 1);
    }
}
