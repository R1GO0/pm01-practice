using System.Globalization;

namespace PM01;

public class Form1 : Form
{
    readonly TextBox a = new() { Text = "6" };
    readonly TextBox b = new() { Text = "3" };
    readonly TextBox c = new() { Text = "7" };
    readonly Label answer = new() { AutoSize = true, AccessibleName = "Результат" };

    public Form1()
    {
        Text = "Площадь треугольника по трём сторонам";
        Font = new Font("Segoe UI", 11);
        ClientSize = new Size(520, 360);
        MinimumSize = new Size(420, 356);
        StartPosition = FormStartPosition.CenterScreen;
        var grid = new TableLayoutPanel
        {
            ColumnCount = 2, RowCount = 6, Dock = DockStyle.Fill,
            Padding = new Padding(20), AutoScroll = true
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(grid);
        var title = new Label { Text = "Формула Герона", AutoSize = true,
            Font = new Font("Segoe UI", 15), Margin = new Padding(4, 0, 4, 12) };
        grid.Controls.Add(title, 0, 0);
        grid.SetColumnSpan(title, 2);
        AddField(a, "Сторона a", 1);
        AddField(b, "Сторона b", 2);
        AddField(c, "Сторона c", 3);
        var button = new Button { Text = "Вычислить площадь", AutoSize = true,
            Padding = new Padding(12, 4, 12, 4), Margin = new Padding(4, 12, 4, 12) };
        button.Click += Calculate;
        grid.Controls.Add(button, 1, 4);
        AcceptButton = button;
        grid.Controls.Add(answer, 0, 5);
        grid.SetColumnSpan(answer, 2);

        void AddField(TextBox input, string name, int row)
        {
            input.AccessibleName = name;
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(4, 6, 4, 6);
            input.TextChanged += (_, _) => answer.Text = "";
            grid.Controls.Add(new Label { Text = name, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            grid.Controls.Add(input, 1, row);
        }
    }

    // Шаг 1. Ввод с точкой или запятой.
    static double Read(TextBox field)
    {
        if (double.TryParse(field.Text.Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double value)) return value;
        field.Focus();
        field.SelectAll();
        throw new FormatException($"Не удалось прочитать число в поле «{field.AccessibleName}».");
    }

    void Calculate(object? sender, EventArgs e)
    {
        try
        {
            // Шаги 2–6 описаны в Triangles.cs.
            double area = Triangles.Heron(Read(a), Read(b), Read(c));
            answer.ForeColor = Color.FromArgb(16, 94, 114);
            answer.Text = $"Площадь S = {area:F2}";
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            answer.ForeColor = Color.DarkRed;
            answer.Text = ex.Message;
        }
    }
}
