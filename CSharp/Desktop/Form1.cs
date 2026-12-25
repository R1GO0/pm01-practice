using Core;

namespace Desktop;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void calculate_Click(object sender, EventArgs e)
    {
        try
        {
            string[] parts = numbers.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int[] a = Array.ConvertAll(parts, int.Parse);
            int p = int.Parse(position.Text);
            int x = int.Parse(value.Text);
            int[] b = ArrayTools.Insert(a, p, x);
            result.Text = string.Join(" ", b);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            result.Text = ex.Message;
        }
        catch (Exception ex) when (ex is FormatException || ex is OverflowException)
        {
            result.Text = "Введите целые числа в диапазоне Int32.";
        }
    }

    internal void Check()
    {
        calculate.PerformClick();
        if (result.Text != "1 9 2 3") throw new Exception(result.Text);
        position.Text = "-1";
        calculate.PerformClick();
        if (!result.Text.StartsWith("Индекс")) throw new Exception(result.Text);
        numbers.Clear();
        position.Text = "0";
        calculate.PerformClick();
        if (result.Text != "9") throw new Exception(result.Text);
    }
}
