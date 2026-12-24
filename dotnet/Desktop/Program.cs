using System.Globalization;
using PM01;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
        ApplicationConfiguration.Initialize();
        using var form = new PracticeForm();
        if (args.Contains("--check")) form.Shown += (_, _) => form.Check();
        Application.Run(form);
    }
}

public sealed class PracticeForm : Form
{
    readonly ComboBox menu = new() { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Задание" };
    readonly Label hint = new() { AutoSize = true, ForeColor = Color.FromArgb(65, 81, 98) };
    readonly TextBox[] fields = [new(), new(), new()];
    readonly Label[] labels = [new(), new(), new()];
    readonly Button run = new() { AutoSize = true, BackColor = Color.FromArgb(17, 79, 120), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    readonly Button browse = new() { Text = "Выбрать файл…", AutoSize = true };
    readonly TextBox result = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White, AccessibleName = "Результат", BorderStyle = BorderStyle.FixedSingle };
    int Mode => menu.SelectedIndex;

    public PracticeForm()
    {
        Text = "ПМ.01   /   Практика";
        Font = new Font("Segoe UI", 11);
        BackColor = Color.FromArgb(245, 248, 250);
        ForeColor = Color.FromArgb(24, 42, 60);
        ClientSize = new Size(740, 592);
        MinimumSize = new Size(540, 536);
        StartPosition = FormStartPosition.CenterScreen;
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2,
            RowCount = 8, Padding = new Padding(24), AutoScroll = true };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 7; i++) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(grid);
        void Row(Control control, int index)
        {
            control.Margin = new Padding(4, 4, 4, 12);
            control.Dock = DockStyle.Fill;
            grid.Controls.Add(control, 0, index);
            grid.SetColumnSpan(control, 2);
        }
        menu.Items.AddRange(["01–04   Треугольник по двум сторонам", "01–04   Треугольник по двум углам",
            "05–08   Среднее кратных k", "13–16   Цилиндры из файла", "17–20   Два метода для строки",
            "21–24   Формула Герона", "25–28   Кусочная функция", "29–32   Логарифм рядом",
            "33–34   Делегат и два наблюдателя"]);
        Row(menu, 0);
        Row(hint, 1);
        for (int i = 0; i < 3; i++)
        {
            labels[i].AutoSize = true;
            labels[i].Anchor = AnchorStyles.Left;
            fields[i].Dock = DockStyle.Fill;
            fields[i].Margin = new Padding(8, 8, 4, 8);
            fields[i].TextChanged += (_, _) => UpdateState();
            fields[i].KeyPress += Filter;
            grid.Controls.Add(labels[i], 0, i + 2);
            grid.Controls.Add(fields[i], 1, i + 2);
        }
        var actions = new FlowLayoutPanel { AutoSize = true, Padding = new Padding(0, 4, 0, 0) };
        run.Padding = browse.Padding = new Padding(12, 4, 12, 4);
        actions.Controls.AddRange([run, browse]);
        Row(actions, 5);
        Row(new Label { Text = "Результат", AutoSize = true }, 6);
        Row(result, 7);
        menu.SelectedIndexChanged += (_, _) => LoadExample();
        run.Click += (_, _) => Solve();
        browse.Click += (_, _) => {
            using var dialog = new OpenFileDialog { Filter = "Текстовые файлы|*.txt|Все файлы|*.*" };
            if (dialog.ShowDialog(this) == DialogResult.OK) fields[0].Text = dialog.FileName;
        };
        AcceptButton = run;
        menu.SelectedIndex = 0;
    }

    void LoadExample()
    {
        (string help, string[] names, string[] values) example = Mode switch
        {
            0 => ("Укажите угол между сторонами в градусах.", ["Сторона a", "Сторона b", "Угол γ"], ["3", "4", "90"]),
            1 => ("Углы прилегают к стороне c. Их сумма меньше 180°.", ["Сторона c", "Угол α", "Угол β"], ["6", "60", "60"]),
            2 => ("Разделите целые числа пробелами. Ноль кратен любому ненулевому k.", ["Массив", "Делитель k"], ["3 4 6 8 12", "3"]),
            3 => ("Одна строка на цилиндр. Сначала радиус, затем высота через пробел.", ["Файл"], [Path.Combine(AppContext.BaseDirectory, "cylinders.txt")]),
            4 => ("Сохраняем первые вхождения. Заглавные и строчные буквы различаются.", ["Строка"], ["банан"]),
            5 => ("Сумма любых двух сторон должна превышать третью.", ["Сторона a", "Сторона b", "Сторона c"], ["6", "3", "7"]),
            6 => ("Допустимы значения от −10 до 10 включительно. Проверьте также ноль.", ["Аргумент x"], ["-1,5"]),
            7 => ("Сравните сумму ряда с ln(x). Нужны x ≥ 1 и 0 < ε < 1.", ["Аргумент x", "Точность ε"], ["1,7", "0,001"]),
            _ => ("Откройте источник и нажмите «Сообщить». Наблюдатели получат одно событие.", [], [])
        };
        var (help, names, values) = example; hint.Text = help;
        browse.Visible = Mode == 3;
        run.Text = Mode switch { 3 => "Прочитать файл", 4 => "Обработать строку", 8 => "Открыть формы", _ => "Вычислить" };
        for (int i = 0; i < 3; i++)
        {
            fields[i].Visible = labels[i].Visible = i < names.Length;
            labels[i].Text = fields[i].AccessibleName = names.ElementAtOrDefault(i) ?? "";
            fields[i].Text = values.ElementAtOrDefault(i) ?? "";
        }
        UpdateState();
    }

    void UpdateState()
    {
        result.Clear();
        run.Enabled = Mode != 7 || fields.Take(2).All(f => !string.IsNullOrWhiteSpace(f.Text));
    }

    void Filter(object? sender, KeyPressEventArgs e)
    {
        if (Mode != 7 || char.IsControl(e.KeyChar)) return;
        var box = (TextBox)sender!;
        if (e.KeyChar == '.') e.KeyChar = ',';
        string rest = box.Text.Remove(box.SelectionStart, box.SelectionLength);
        e.Handled = !char.IsAsciiDigit(e.KeyChar) && !(e.KeyChar == ',' && !rest.Contains(','));
    }

    void Solve()
    {
        result.Clear();
        result.ForeColor = ForeColor;
        string input = fields[0].Text;
        double N(int i) => Cylinders.Number(fields[i].Text);
        try
        {
            switch (Mode)
            {
                case 0:
                case 1:
                    var (s, p) = Mode == 0 ? Triangles.TwoSides(N(0), N(1), N(2)) : Triangles.TwoAngles(N(0), N(1), N(2));
                    result.Text = $"Площадь S = {s:G10}\r\nПериметр P = {p:G10}";
                    break;
                case 2:
                    var values = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
                    result.Text = $"Среднее = {Multiples.Average(values, int.Parse(fields[1].Text)):G10}";
                    break;
                case 3:
                    result.Lines = Cylinders.Report(File.ReadLines(input)).ToArray();
                    break;
                case 4:
                    result.Text = $"В обратном порядке → {StringTools.Reverse(input)}\r\nБез повторов → {StringTools.Unique(input)}";
                    break;
                case 5: result.Text = $"Площадь S = {Triangles.Heron(N(0), N(1), N(2)):F2}"; break;
                case 6: result.Text = $"F(x) = {Function.F(N(0)):G10}"; break;
                case 7:
                    var (sum, exact, count) = LogSeries.Calculate(N(0), N(1));
                    result.Text = $"Сумма = {sum:F10}\r\nln(x) = {exact:F10}\r\nЧленов ряда = {count}\r\nАбсолютная ошибка = {Math.Abs(sum - exact):G5}";
                    break;
                case 8:
                    new Form1().Show(this);
                    result.Text = "Закройте одного наблюдателя и отправьте ещё одно сообщение.";
                    break;
            }
        }
        catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            result.ForeColor = Color.DarkRed;
            result.Text = ex.Message;
        }
    }

    // Короткий прогон реальных кнопок и полей, доступен через --check.
    internal void Check()
    {
        try
        {
            string[] expected = ["Периметр P = 12", "Периметр P = 18", "Среднее = 7", "V = 37,6991", "бан", "8,94", "-0,83205", "Членов ряда = 15"];
            for (int i = 0; i < expected.Length; i++)
            {
                menu.SelectedIndex = i;
                run.PerformClick();
                if (!result.Text.Contains(expected[i])) throw new Exception($"Раздел {i}: {result.Text}");
            }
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
            menu.SelectedIndex = 8;
            run.PerformClick();
            var source = OwnedForms.OfType<Form1>().Single();
            source.CheckObservers();
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); Environment.ExitCode = 1; }
        finally { Close(); }
    }
}
