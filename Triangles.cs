namespace PM01;

public static class Triangles
{
    static double Radians(double degrees) => degrees * Math.PI / 180;

    static void CheckLengths(params double[] sides)
    {
        if (sides.Any(x => !double.IsFinite(x) || x <= 0))
            throw new ArgumentException("Данные не корректны! Длины должны быть больше нуля.");
    }

    // 1–4, а. Угол gamma лежит между сторонами a и b.
    public static (double Area, double Perimeter) TwoSides(double a, double b, double gamma)
    {
        CheckLengths(a, b);
        if (!(gamma > 0 && gamma < 180))
            throw new ArgumentException("Угол должен быть больше 0° и меньше 180°.");
        double g = Radians(gamma);
        double c = Math.Sqrt(a * a + b * b - 2 * a * b * Math.Cos(g));
        return (a * b * Math.Sin(g) / 2, a + b + c);
    }

    // 1–4, б. Сторона c соединяет вершины с углами alpha и beta.
    public static (double Area, double Perimeter) TwoAngles(double c, double alpha, double beta)
    {
        CheckLengths(c);
        if (!(alpha > 0 && beta > 0 && alpha + beta < 180))
            throw new ArgumentException("Нужны два положительных угла с суммой меньше 180°.");
        double g = Radians(180 - alpha - beta);
        double a = c * Math.Sin(Radians(alpha)) / Math.Sin(g);
        double b = c * Math.Sin(Radians(beta)) / Math.Sin(g);
        return (a * b * Math.Sin(g) / 2, a + b + c);
    }
}
