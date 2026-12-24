namespace PM01;

public static class LogSeries
{
    public static (double Sum, double Reference, int Count) Calculate(double x, double epsilon)
    {
        if (!double.IsFinite(x) || x < 1)
            throw new ArgumentException("Допустимы значения x ≥ 1.");
        if (!(epsilon > 0 && epsilon < 1))
            throw new ArgumentException("Точность должна быть больше 0 и меньше 1.");

        // При x > 2 исходный ряд расходится. ln(x) = 2^m · ln(корень степени 2^m из x).
        double y = x, factor = 1;
        while (y > 1.8)
        {
            y = Math.Sqrt(y);
            factor *= 2;
        }
        double t = y - 1;
        double term = factor * t;
        double sum = term;
        for (int k = 1; k < 5_000_000; k++)
        {
            double next = -term * t * k / (k + 1);
            sum += next;
            // Сравниваем два слагаемых, как в задании. Оба уже включены в сумму.
            if (Math.Abs(next - term) < epsilon)
                return (sum, Math.Log(x), k + 1);
            term = next;
        }
        throw new ArgumentException("Превышен лимит в 5 млн членов. Увеличьте epsilon.");
    }
}
