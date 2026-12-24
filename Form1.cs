using System.Globalization;
using PM01;

public sealed class Form1 : Form
{
    readonly Label[] labels = [new() { Text = "Сторона a", AutoSize = true, Anchor = AnchorStyles.Left }, new() { Text = "Сторона b", AutoSize = true, Anchor = AnchorStyles.Left }, new() { Text = "Угол γ", AutoSize = true, Anchor = AnchorStyles.Left }];
    readonly TextBox[] fields = [new() { Text = "3" }, new() { Text = "4" }, new() { Text = "90" }];
    readonly TextBox result = new() { Multiline = true, ReadOnly = true, BackColor = Color.White,
        AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
    readonly Button run = new() { Text = "Вычислить", AutoSize = true, Padding = new Padding(12, 4, 12, 4) };
    readonly ComboBox mode = new() { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Способ расчёта" };

    public Form1()
    {
        Text = "Треугольник по сторонам и углам";
        Font = new Font("Segoe UI", 11);
        ClientSize = new Size(640, 512);
        MinimumSize = new Size(480, 368);
        StartPosition = FormStartPosition.CenterScreen;
        var grid = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Fill,
            Padding = new Padding(20), AutoScroll = true };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(grid);
        int row = 0;
        void Row(Control control, bool fill = false)
        {
            grid.RowCount = row + 1;
            grid.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(4, 4, 4, 8);
            grid.Controls.Add(control, 0, row++);
            grid.SetColumnSpan(control, 2);
        }
        Row(new Label { Text = "Треугольник по сторонам и углам", Font = new Font("Segoe UI", 15), AutoSize = true });
        Row(new Label { Text = "Углы вводятся в градусах.", AutoSize = true });
        mode.Items.AddRange(["Две стороны и угол между ними", "Сторона и два прилежащих угла"]);
        mode.SelectedIndex = 0;
        mode.SelectedIndexChanged += (_, _) =>
        {
            string[] names = mode.SelectedIndex == 0 ? ["Сторона a", "Сторона b", "Угол γ"] : ["Сторона c", "Угол α", "Угол β"];
            string[] example = mode.SelectedIndex == 0 ? ["3", "4", "90"] : ["6", "60", "60"];
            for (int i = 0; i < fields.Length; i++)
            {
                labels[i].Text = fields[i].AccessibleName = names[i];
                fields[i].Text = example[i];
            }
            result.Clear();
        };
        Row(mode);
        for (int i = 0; i < fields.Length; i++)
        {
            grid.RowCount = row + 1;
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fields[i].AccessibleName = labels[i].Text;
            fields[i].Dock = DockStyle.Fill;
            fields[i].Margin = new Padding(4, 6, 4, 6);
            fields[i].TextChanged += (_, _) => result.Clear();
            grid.Controls.Add(labels[i], 0, row);
            grid.Controls.Add(fields[i], 1, row++);
        }
        var actions = new FlowLayoutPanel { AutoSize = true };
        actions.Controls.Add(run);

        run.Click += Calculate;
        AcceptButton = run;
        Row(actions);
        Row(result, true);
    }

    double Number(int index)
    {
        string input = fields[index].Text.Replace(',', '.');
        if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            && double.IsFinite(value)) return value;
        fields[index].Focus();
        throw new FormatException($"Введите число в поле «{labels[index].Text}».");
    }
    void Calculate(object? sender, EventArgs e)
    {
        result.Clear();
        result.ForeColor = Color.FromArgb(16, 94, 114);
        try
        {
            var (s, p) = mode.SelectedIndex == 0
                ? Triangles.TwoSides(Number(0), Number(1), Number(2))
                : Triangles.TwoAngles(Number(0), Number(1), Number(2));
            result.Text = $"Площадь S = {s:G10}\r\nПериметр P = {p:G10}";
        }
        catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
            or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            result.ForeColor = Color.DarkRed;
            result.Text = ex.Message;
        }
    }
}
