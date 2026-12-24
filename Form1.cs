using System.Globalization;
using PM01;

public sealed class Form1 : Form
{
    readonly Label[] labels = [new() { Text = "Файл", AutoSize = true, Anchor = AnchorStyles.Left }];
    readonly TextBox[] fields = [new() { Text = "cylinders.txt" }];
    readonly TextBox result = new() { Multiline = true, ReadOnly = true, BackColor = Color.White,
        AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
    readonly Button run = new() { Text = "Прочитать файл", AutoSize = true, Padding = new Padding(12, 4, 12, 4) };

    public Form1()
    {
        Text = "Цилиндры из файла";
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
        Row(new Label { Text = "Цилиндры из файла", Font = new Font("Segoe UI", 15), AutoSize = true });
        Row(new Label { Text = "Каждая строка задаёт радиус и высоту через пробел.", AutoSize = true });
        fields[0].Text = Path.Combine(AppContext.BaseDirectory, "cylinders.txt");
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
        var browse = new Button { Text = "Выбрать файл…", AutoSize = true, Padding = run.Padding };
        browse.Click += (_, _) =>
        {
            using var dialog = new OpenFileDialog { Filter = "Текстовые файлы|*.txt|Все файлы|*.*" };
            if (dialog.ShowDialog(this) == DialogResult.OK) fields[0].Text = dialog.FileName;
        };
        actions.Controls.Add(browse);
        run.Click += Calculate;
        AcceptButton = run;
        Row(actions);
        Row(result, true);
    }

    void Calculate(object? sender, EventArgs e)
    {
        result.Clear();
        result.ForeColor = Color.FromArgb(16, 94, 114);
        try
        {
            result.Lines = Cylinders.Report(File.ReadLines(fields[0].Text)).ToArray();
        }
        catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
            or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            result.ForeColor = Color.DarkRed;
            result.Text = ex.Message;
        }
    }
}
