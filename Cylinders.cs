using System.Globalization;

namespace PM01;

public static class Cylinders
{
    public static double Number(string input)
    {
        if (!double.TryParse(input.Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
            throw new FormatException("Введите конечное число вместо «" + input + "».");
        return value;
    }

    public static (double Base, double Lateral, double Volume) Calculate(double r, double h)
    {
        if (!(r > 0 && h > 0)) throw new ArgumentException("Требуются r > 0 и h > 0.");
        double area = Math.PI * r * r;
        double side = 2 * Math.PI * r * h;
        double volume = area * h;
        if (!double.IsFinite(area + side + volume))
            throw new ArgumentException("Слишком большие значения.");
        return (area, side, volume);
    }

    // Ошибка в одной строке не мешает разобрать следующие.
    public static IEnumerable<string> Report(IEnumerable<string> lines)
    {
        int n = 0;
        foreach (string line in lines)
        {
            n++;
            string result;
            try
            {
                string[] cells = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (cells.Length != 2) throw new FormatException("Укажите радиус и высоту через пробел.");
                var (area, side, volume) = Calculate(Number(cells[0]), Number(cells[1]));
                result = $"S осн. = {area:F4}    S бок. = {side:F4}    V = {volume:F4}";
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException)
            {
                result = ex.Message;
            }
            yield return $"{n}.  {result}";
        }
        if (n == 0) yield return "Файл пуст. Добавьте строки с радиусом и высотой.";
    }
}
