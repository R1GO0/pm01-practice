namespace PM01;

public static class Triangles
{
    static void CheckLengths(params double[] sides)
    {
        if (sides.Any(x => !double.IsFinite(x) || x <= 0))
            throw new ArgumentException("Данные не корректны! Длины должны быть больше нуля.");
    }

    // 21–24. Условия записаны отдельно для составления таблицы путей.
    public static double Heron(double a, double b, double c)
    {
        CheckLengths(a, b, c);
        if (a + b <= c) throw new ArgumentException("Треугольник нельзя построить! a + b ≤ c");
        if (a + c <= b) throw new ArgumentException("Треугольник нельзя построить! a + c ≤ b");
        if (b + c <= a) throw new ArgumentException("Треугольник нельзя построить! b + c ≤ a");
        double p = (a + b + c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }
}
