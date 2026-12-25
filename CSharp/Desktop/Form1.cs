using Core;
using System.Globalization;

namespace Desktop;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private double ReadNumber(TextBox field)
    {
        if (double.TryParse(field.Text.Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double value) && double.IsFinite(value))
            return value;
        field.Focus();
        field.SelectAll();
        throw new ArgumentException("Введите число в поле " + field.Name + ".");
    }

    private void calculate_Click(object sender, EventArgs e)
    {
        try
        {
            var a = new ComplexNumber(ReadNumber(real1), ReadNumber(imag1));
            var b = new ComplexNumber(ReadNumber(real2), ReadNumber(imag2));
            double k = ReadNumber(factor);
            result.Lines = new string[] {
                $"A = {a}", $"B = {b}",
                $"A == B: {a == b}", $"A != B: {a != b}",
                $"Сопряжённое A = {a.Conjugate()}",
                $"A * k = {a.Multiply(k)}", $"A * B = {a.Multiply(b)}"
            };
        }
        catch (ArgumentException error)
        {
            result.Text = error.Message;
        }
    }

    internal void Check()
    {
        calculate.PerformClick();
        if (!result.Text.Contains("A * B = -5 + 10i") || !result.Text.Contains("A != B: True")
            || !result.Text.Contains("A * k = 2 + 4i") || !result.Text.Contains("Сопряжённое A = 1 - 2i"))
            throw new Exception(result.Text);
        real2.Text = "1";
        imag2.Text = "2";
        calculate.PerformClick();
        if (!result.Text.Contains("A == B: True")) throw new Exception(result.Text);
        factor.Clear();
        calculate.PerformClick();
        if (!result.Text.StartsWith("Введите")) throw new Exception(result.Text);
    }
}
