# 17–20 · Класс для обработки строк · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[StringTools.cs](#stringtoolscs) · [Program.cs](#programcs) · [Form1.cs](#form1cs) · [Самопроверка](#самопроверка)

## StringTools.cs

Файл в архиве — «StringTools.cs».

### Строки 8–13

~~~text
  8      private static IEnumerable<string> Letters(string text)
 10          var it = StringInfo.GetTextElementEnumerator(text);
 11          while (it.MoveNext()) yield return it.GetTextElement();
~~~

GetTextElementEnumerator выделяет текстовые элементы Unicode. MoveNext переводит перечислитель на следующий элемент, GetTextElement читает его. yield return отдаёт по одному элементу, сохраняя состояние между вызовами.

### Строки 14–15

~~~text
 14      public static string Reverse(string text) => string.Concat(Letters(text).Reverse());
~~~

Reverse должен сначала получить все элементы, ведь последняя буква станет первой. Concat склеивает результат без разделителя. Для A😀Б получится Б😀A. Разворот отдельных char мог бы разорвать пару UTF-16.

### Строки 16–21

~~~text
 16      public static string Unique(string text)
 18          var seen = new HashSet<string>();
 19          return string.Concat(Letters(text).Where(letter => seen.Add(letter)));
~~~

HashSet создаётся заново при каждом вызове. Add сразу и проверяет, и добавляет. Для АБАВ возвращаются true, true, false, true. Where пропускает только элементы с true. Исходный порядок сохраняется благодаря обходу текста.

## Program.cs

Файл в архиве — «Program.cs».

### Строки 5–8

~~~text
  5      [STAThread]
  6      static void Main()
  8          CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
~~~

[STAThread] задаёт однопоточную модель COM для главного потока Windows Forms. Это важно для системных диалогов и буфера обмена. Атрибут не запрещает программе создавать другие потоки. Main — точка входа. CurrentCulture задаёт привычное русское форматирование чисел. Явная InvariantCulture при разборе имеет приоритет над текущей культурой.

### Строки 9–12

~~~text
  9          ApplicationConfiguration.Initialize();
 10          Application.Run(new Form1());
~~~

Initialize настраивает приложение до создания окна. Application.Run запускает цикл обработки сообщений. Он вызывает обработчики при действиях пользователя и завершается при закрытии главной формы.

## Form1.cs

Файл в архиве — «Form1.cs».

### Строки 4–11

~~~text
  4  public sealed class Form1 : Form
  6      readonly Label[] labels = [new() { Text = "Строка", AutoSize = true, Anchor = AnchorStyles.Left }];
  7      readonly TextBox[] fields = [new() { Text = "банан" }];
  8      readonly TextBox result = new() { Multiline = true, ReadOnly = true, BackColor = Color.White,
  9          AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
 10      readonly Button run = new() { Text = "Обработать строку", AutoSize = true, Padding = new Padding(12, 4, 12, 4) };
~~~

Form1 наследует Form, sealed запрещает дальнейшее наследование. Поля readonly фиксируют ссылки на элементы управления, их текст можно менять. Подпись и поле с одинаковым индексом относятся к одному аргументу. ReadOnly у результата запрещает ручное редактирование, но код может обновлять его.

### Строки 12–24

~~~text
 12      public Form1()
 14          Text = "Класс для обработки строк";
 15          Font = new Font("Segoe UI", 11);
 16          ClientSize = new Size(640, 424);
 17          MinimumSize = new Size(480, 368);
 18          StartPosition = FormStartPosition.CenterScreen;
 19          var grid = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Fill,
 20              Padding = new Padding(20), AutoScroll = true };
 21          grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
 22          grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
 23          Controls.Add(grid);
 24          int row = 0;
~~~

Конструктор собирает окно один раз. ClientSize относится к рабочей области. DockStyle.Fill занимает выделенную область. Первая колонка подстраивается под подписи, вторая забирает оставшуюся ширину. Controls.Add подключает созданный объект к родительскому контейнеру.

### Строки 25–35

~~~text
 25          void Row(Control control, bool fill = false)
 27              grid.RowCount = row + 1;
 28              grid.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
 29              control.Dock = DockStyle.Fill;
 30              control.Margin = new Padding(4, 4, 4, 8);
 31              grid.Controls.Add(control, 0, row++);
 32              grid.SetColumnSpan(control, 2);
 34          Row(new Label { Text = "Класс для обработки строк", Font = new Font("Segoe UI", 15), AutoSize = true });
 35          Row(new Label { Text = "Регистр букв и пробелы учитываются.", AutoSize = true });
~~~

Локальная функция Row видит grid и row из конструктора. Необязательный fill управляет высотой. row++ передаёт текущий индекс и только затем увеличивает его. SetColumnSpan позволяет заголовку или результату занять обе колонки.

### Строки 36–49

~~~text
 37          for (int i = 0; i < fields.Length; i++)
 39              grid.RowCount = row + 1;
 40              grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
 41              fields[i].AccessibleName = labels[i].Text;
 42              fields[i].Dock = DockStyle.Fill;
 43              fields[i].Margin = new Padding(4, 6, 4, 6);
 44              fields[i].TextChanged += (_, _) => result.Clear();
 45              grid.Controls.Add(labels[i], 0, row);
 46              grid.Controls.Add(fields[i], 1, row++);
 48          var actions = new FlowLayoutPanel { AutoSize = true };
 49          actions.Controls.Add(run);
~~~

Цикл привязывает поля к строкам. TextChanged очищает старый результат. Два _ в лямбде означают, что отправитель и аргументы события не используются. Обработчик выполнится позже, при изменении текста.

### Строки 50–56

~~~text
 51          run.Click += Calculate;
 52          AcceptButton = run;
 53          Row(actions);
 54          Row(result, true);
~~~

Click += Calculate регистрирует метод без немедленного вызова. AcceptButton позволяет Enter запустить то же действие. Отдельно передавать значения при подписке не надо, обработчик прочитает их в момент нажатия.

### Строки 57–73

~~~text
 57      void Calculate(object? sender, EventArgs e)
 59          result.Clear();
 60          result.ForeColor = Color.FromArgb(16, 94, 114);
 61          try
 63              string text = fields[0].Text;
 64              result.Text = $"В обратном порядке → {StringTools.Reverse(text)}\r\nБез повторов → {StringTools.Unique(text)}";
 66          catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
 67              or IOException or UnauthorizedAccessException or NotSupportedException)
 69              result.ForeColor = Color.DarkRed;
 70              result.Text = ex.Message;
~~~

Обе операции получают одну исходную строку. Уникальные буквы не вычисляются из перевёрнутого результата. Иначе для слова «банан» порядок первых вхождений изменился бы. Фильтр catch с when обрабатывает перечисленные виды исключений. Неожиданные ошибки он пропускает дальше.

## Самопроверка

**Почему уникальные символы слова «мама» дают «ма», хотя обе буквы повторяются?**

Здесь оставлено первое вхождение каждой буквы. Если нужны только встречающиеся ровно раз, придётся считать частоты. Регистр и канонические формы Unicode тоже имеют значение.
