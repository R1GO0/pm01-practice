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
  8      readonly TextBox result = new() { Multiline = true, ReadOnly = true,
  9          AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
 10      readonly Button run = new() { Text = "Обработать строку", AutoSize = true };
~~~

Form1 наследует Form, sealed запрещает дальнейшее наследование. Поля readonly фиксируют ссылки на элементы управления, их текст можно менять. Подпись и поле с одинаковым индексом относятся к одному аргументу. ReadOnly у результата запрещает ручное редактирование, но код может обновлять его.

### Строки 12–23

~~~text
 12      public Form1()
 14          Text = "Класс для обработки строк";
 15          ClientSize = new Size(640, 424);
 16          MinimumSize = new Size(480, 368);
 17          StartPosition = FormStartPosition.CenterScreen;
 18          var grid = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Fill,
 19              AutoScroll = true };
 20          grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
 21          grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
 22          Controls.Add(grid);
 23          int row = 0;
~~~

Конструктор собирает окно один раз. ClientSize относится к рабочей области. DockStyle.Fill занимает выделенную область. Первая колонка подстраивается под подписи, вторая забирает оставшуюся ширину. Controls.Add подключает созданный объект к родительскому контейнеру.

### Строки 24–33

~~~text
 24          void Row(Control control, bool fill = false)
 26              grid.RowCount = row + 1;
 27              grid.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
 28              control.Dock = DockStyle.Fill;
 29              grid.Controls.Add(control, 0, row++);
 30              grid.SetColumnSpan(control, 2);
 32          Row(new Label { Text = "Класс для обработки строк", AutoSize = true });
 33          Row(new Label { Text = "Регистр букв и пробелы учитываются.", AutoSize = true });
~~~

Локальная функция Row видит grid и row из конструктора. Необязательный fill управляет высотой. row++ передаёт текущий индекс и только затем увеличивает его. SetColumnSpan позволяет заголовку или результату занять обе колонки.

### Строки 34–46

~~~text
 35          for (int i = 0; i < fields.Length; i++)
 37              grid.RowCount = row + 1;
 38              grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
 39              fields[i].AccessibleName = labels[i].Text;
 40              fields[i].Dock = DockStyle.Fill;
 41              fields[i].TextChanged += (_, _) => result.Clear();
 42              grid.Controls.Add(labels[i], 0, row);
 43              grid.Controls.Add(fields[i], 1, row++);
 45          var actions = new FlowLayoutPanel { AutoSize = true };
 46          actions.Controls.Add(run);
~~~

Цикл привязывает поля к строкам. TextChanged очищает старый результат. Два _ в лямбде означают, что отправитель и аргументы события не используются. Обработчик выполнится позже, при изменении текста.

### Строки 47–53

~~~text
 48          run.Click += Calculate;
 49          AcceptButton = run;
 50          Row(actions);
 51          Row(result, true);
~~~

Click += Calculate регистрирует метод без немедленного вызова. AcceptButton позволяет Enter запустить то же действие. Отдельно передавать значения при подписке не надо, обработчик прочитает их в момент нажатия.

### Строки 54–68

~~~text
 54      void Calculate(object? sender, EventArgs e)
 56          result.Clear();
 57          try
 59              string text = fields[0].Text;
 60              result.Text = $"В обратном порядке → {StringTools.Reverse(text)}\r\nБез повторов → {StringTools.Unique(text)}";
 62          catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
 63              or IOException or UnauthorizedAccessException or NotSupportedException)
 65              result.Text = ex.Message;
~~~

Обе операции получают одну исходную строку. Уникальные буквы не вычисляются из перевёрнутого результата. Иначе для слова «банан» порядок первых вхождений изменился бы. Фильтр catch с when обрабатывает перечисленные виды исключений. Неожиданные ошибки он пропускает дальше.

## Самопроверка

**Почему уникальные символы слова «мама» дают «ма», хотя обе буквы повторяются?**

Здесь оставлено первое вхождение каждой буквы. Если нужны только встречающиеся ровно раз, придётся считать частоты. Регистр и канонические формы Unicode тоже имеют значение.
