# 13–16 · Цилиндры из файла · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[Cylinders.cs](#cylinderscs) · [Program.cs](#programcs) · [Form1.cs](#form1cs) · [Самопроверка](#самопроверка)

## Cylinders.cs

Файл в архиве — «Cylinders.cs».

### Строки 7–14

~~~text
  7      public static double Number(string input)
  9          if (!double.TryParse(input.Replace(',', '.'), NumberStyles.Float,
 10              CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
 11              throw new FormatException("Введите конечное число вместо «" + input + "».");
 12          return value;
~~~

Нормализуем разделитель и явно задаём культуру. Если TryParse вернул false, правая часть || не нужна. Успешный разбор ещё не исключает бесконечность, поэтому есть IsFinite.

### Строки 15–20

~~~text
 15      public static (double Base, double Lateral, double Volume) Calculate(double r, double h)
 17          if (!(r > 0 && h > 0)) throw new ArgumentException("Требуются r > 0 и h > 0.");
 18          double area = Math.PI * r * r;
 19          double side = 2 * Math.PI * r * h;
 20          double volume = area * h;
~~~

Кортеж хранит три величины. При r = 2 и h = 3 площадь круга 4π, боковая поверхность равна длине окружности на высоту, то есть 12π, объём тоже 12π. Совпадение чисел случайно, единицы разные.

### Строки 21–26

~~~text
 21          if (!double.IsFinite(area + side + volume))
 22              throw new ArgumentException("Слишком большие значения.");
 23          return (area, side, volume);
 26      // Ошибка в одной строке не мешает разобрать следующие.
~~~

Проверяется конечность суммы положительных результатов. Это консервативная проверка — сумма может переполниться, даже если отдельно результаты ещё представимы.

### Строки 27–33

~~~text
 27      public static IEnumerable<string> Report(IEnumerable<string> lines)
 29          int n = 0;
 30          foreach (string line in lines)
 32              n++;
 33              string result;
~~~

IEnumerable позволяет передать последовательность строк из файла или массива. Итератор начинает работу при перечислении. Номер увеличивается до разбора, поэтому ошибочные строки тоже нумеруются.

### Строки 34–37

~~~text
 34              try
 36                  string[] cells = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
 37                  if (cells.Length != 2) throw new FormatException("Укажите радиус и высоту через пробел.");
~~~

null с явным типом `char[]?` выбирает перегрузку Split по пробельным символам. RemoveEmptyEntries убирает пустые части между несколькими пробелами. Проверка длины защищает оба индекса и замечает лишний столбец.

### Строки 38–44

~~~text
 38                  var (area, side, volume) = Calculate(Number(cells[0]), Number(cells[1]));
 39                  result = $"S осн. = {area:F4}    S бок. = {side:F4}    V = {volume:F4}";
 41              catch (Exception ex) when (ex is FormatException or ArgumentException)
 43                  result = ex.Message;
~~~

Распаковка кортежа присваивает значения по порядку. F4 задаёт четыре знака после разделителя. Внутренний catch превращает плохую строку в текст отчёта, следующая строка всё равно обработается.

### Строки 45–49

~~~text
 45              yield return $"{n}.  {result}";
 47          if (n == 0) yield return "Файл пуст. Добавьте строки с радиусом и высотой.";
~~~

yield return отдаёт один результат и сохраняет место продолжения. Он вынесен за try с catch, где C# запрещает yield return. Если строк совсем не было, выполняется отдельная ветвь.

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
  6      readonly Label[] labels = [new() { Text = "Файл", AutoSize = true, Anchor = AnchorStyles.Left }];
  7      readonly TextBox[] fields = [new() { Text = "cylinders.txt" }];
  8      readonly TextBox result = new() { Multiline = true, ReadOnly = true,
  9          AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
 10      readonly Button run = new() { Text = "Прочитать файл", AutoSize = true };
~~~

Form1 наследует Form, sealed запрещает дальнейшее наследование. Поля readonly фиксируют ссылки на элементы управления, их текст можно менять. Подпись и поле с одинаковым индексом относятся к одному аргументу. ReadOnly у результата запрещает ручное редактирование, но код может обновлять его.

### Строки 12–23

~~~text
 12      public Form1()
 14          Text = "Цилиндры из файла";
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
 32          Row(new Label { Text = "Цилиндры из файла", AutoSize = true });
 33          Row(new Label { Text = "Каждая строка задаёт радиус и высоту через пробел.", AutoSize = true });
~~~

Локальная функция Row видит grid и row из конструктора. Необязательный fill управляет высотой. row++ передаёт текущий индекс и только затем увеличивает его. SetColumnSpan позволяет заголовку или результату занять обе колонки.

### Строки 34–46

~~~text
 34          fields[0].Text = Path.Combine(AppContext.BaseDirectory, "cylinders.txt");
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

### Строки 47–52

~~~text
 47          var browse = new Button { Text = "Выбрать файл…", AutoSize = true };
 48          browse.Click += (_, _) =>
 50              using var dialog = new OpenFileDialog { Filter = "Текстовые файлы|*.txt|Все файлы|*.*" };
 51              if (dialog.ShowDialog(this) == DialogResult.OK) fields[0].Text = dialog.FileName;
~~~

using var гарантирует освобождение OpenFileDialog. Фильтр задаёт пары описаний и масок. ShowDialog приостанавливает этот обработчик до ответа пользователя. Только OK переносит путь в поле. При отмене прежний путь остаётся.

### Строки 53–59

~~~text
 53          actions.Controls.Add(browse);
 54          run.Click += Calculate;
 55          AcceptButton = run;
 56          Row(actions);
 57          Row(result, true);
~~~

Click += Calculate регистрирует метод без немедленного вызова. AcceptButton позволяет Enter запустить то же действие. Отдельно передавать значения при подписке не надо, обработчик прочитает их в момент нажатия.

### Строки 60–73

~~~text
 60      void Calculate(object? sender, EventArgs e)
 62          result.Clear();
 63          try
 65              result.Lines = Cylinders.Report(File.ReadLines(fields[0].Text)).ToArray();
 67          catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
 68              or IOException or UnauthorizedAccessException or NotSupportedException)
 70              result.Text = ex.Message;
~~~

ReadLines перечисляет файл по строкам. Report формирует отчёт, ToArray материализует все результаты для свойства Lines. Экономится память на исходных строках, но готовый отчёт хранится целиком. Ошибка открытия файла относится к форме, ошибка одной пары чисел — к Report. Фильтр catch с when обрабатывает перечисленные виды исключений. Неожиданные ошибки он пропускает дальше.

## Самопроверка

**Чем отличается пустая строка от пустого файла?**

Строка пробелов будет пронумерована и даст ошибку формата. Только при нуле строк n останется равным нулю.
