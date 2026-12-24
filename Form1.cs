using System.Globalization;
using PM01;

public sealed class Form1 : Form
{
    readonly Label[] labels = [new() { Text = "Аргумент x", AutoSize = true, Anchor = AnchorStyles.Left }, new() { Text = "Точность ε", AutoSize = true, Anchor = AnchorStyles.Left }];
    readonly TextBox[] fields = [new() { Text = "1,7" }, new() { Text = "0,001" }];
    readonly TextBox result = new() { Multiline = true, ReadOnly = true, BackColor = Color.White,
        AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
    readonly Button run = new() { Text = "Вычислить", AutoSize = true, Padding = new Padding(12, 4, 12, 4) };

    public Form1()
    {
        Text = "Логарифм рядом";
        Font = new Font("Segoe UI", 11);
        ClientSize = new Size(640, 424);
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
        Row(new Label { Text = "Логарифм рядом", Font = new Font("Segoe UI", 15), AutoSize = true });
        Row(new Label { Text = "Условия для расчёта    x ≥ 1    и    0 < ε < 1", AutoSize = true });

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
        foreach (var field in fields)
        {
            field.TextChanged += (_, _) => run.Enabled = fields.All(f => !string.IsNullOrWhiteSpace(f.Text));
            field.KeyPress += Filter;
        }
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

    void Filter(object? sender, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar)) return;
        var box = (TextBox)sender!;
        if (e.KeyChar == '.') e.KeyChar = ',';
        string rest = box.Text.Remove(box.SelectionStart, box.SelectionLength);
        e.Handled = !char.IsAsciiDigit(e.KeyChar) && !(e.KeyChar == ',' && !rest.Contains(','));
    }

    void Calculate(object? sender, EventArgs e)
    {
        result.Clear();
        result.ForeColor = Color.FromArgb(16, 94, 114);
        try
        {
            var (sum, exact, count) = LogSeries.Calculate(Number(0), Number(1));
            result.Text = $"Сумма = {sum:F10}\r\nln(x) = {exact:F10}\r\nЧленов ряда = {count}\r\nАбсолютная ошибка = {Math.Abs(sum - exact):G5}";
        }
        catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
            or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            result.ForeColor = Color.DarkRed;
            result.Text = ex.Message;
        }
    }

    internal void Check()
    {
        try
        {
            run.PerformClick();
            if (!result.Text.Contains("Членов ряда = 15")) throw new Exception(result.Text);
            var dot = new KeyPressEventArgs('.');
            fields[0].Text = "1";
            Filter(fields[0], dot);
            if (dot.Handled || dot.KeyChar != ',') throw new Exception("Замена точки");
            fields[0].Text = "1,7";
            fields[0].SelectionLength = 0;
            foreach (char key in new[] { 'а', '-', ',', '.' })
            {
                var invalid = new KeyPressEventArgs(key);
                Filter(fields[0], invalid);
                if (!invalid.Handled) throw new Exception($"Пропущен символ {key}");
            }
            var erase = new KeyPressEventArgs('\b');
            Filter(fields[0], erase);
            if (erase.Handled) throw new Exception("Backspace заблокирован");
            fields[1].Clear();
            if (run.Enabled || result.Text != "") throw new Exception("Пустое поле");
            fields[1].Text = "0,000001";
            run.PerformClick();
            if (!result.Text.Contains("Членов ряда = 32")) throw new Exception(result.Text);
            fields[1].Text = "1,5";
            run.PerformClick();
            if (!result.Text.Contains("Точность") || result.Text.Contains("Сумма")) throw new Exception(result.Text);
            fields[1].Text = "0,001";
            fields[0].Text = "-0,45";
            run.PerformClick();
            if (!result.Text.Contains("x ≥ 1")) throw new Exception(result.Text);
            fields[0].Text = "1";
            run.PerformClick();
            if (!result.Text.Contains("Членов ряда = 2")) throw new Exception(result.Text);
            foreach (var eps in new[] { "0", "1" })
            {
                fields[1].Text = eps;
                run.PerformClick();
                if (!result.Text.Contains("Точность")) throw new Exception(result.Text);
            }
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); Environment.ExitCode = 1; }
        finally { Close(); }
    }
}
