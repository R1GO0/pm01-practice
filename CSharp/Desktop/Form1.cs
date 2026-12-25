using Core;

namespace Desktop;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();  // Создаём элементы из конструктора формы.
    }

    private void calculate_Click(object sender, EventArgs e)
    {
        try
        {
            string[] parts = numbers.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);  // Пропускаем повторные пробелы.
            int[] a = Array.ConvertAll(parts, int.Parse);  // Преобразуем каждую часть строки в целое число.
            int p = int.Parse(position.Text);
            int x = int.Parse(value.Text);
            int[] b = ArrayTools.Insert(a, p, x);  // Вызываем метод из библиотеки.
            result.Text = string.Join(" ", b);  // Показываем новый массив.
        }
        catch (ArgumentOutOfRangeException ex)
        {
            result.Text = ex.Message.Split(Environment.NewLine)[0];
        }
        catch (Exception ex) when (ex is FormatException || ex is OverflowException)
        {
            result.Text = "Введите целые числа в диапазоне от −2147483648 до 2147483647.";
        }
    }

    internal void Check()
    {
        calculate.PerformClick();  // Проверяем кнопку на начальном примере.
        if (result.Text != "1 9 2 3") throw new Exception(result.Text);
        position.Text = "-1";
        calculate.PerformClick();
        if (!result.Text.StartsWith("Индекс")) throw new Exception(result.Text);
        numbers.Clear();  // Проверяем вставку в пустой массив.
        position.Text = "0";
        calculate.PerformClick();
        if (result.Text != "9") throw new Exception(result.Text);
    }
}
