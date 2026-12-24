# 05–08 · Среднее чисел, кратных k · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[Multiples.cs](#multiplescs) · [Program.cs](#programcs) · [Form1.cs](#form1cs) · [Самопроверка](#самопроверка)

## Multiples.cs

Файл в архиве — «Multiples.cs».

### Строки 5–9

~~~text
  5      /// <summary>Вычисляет среднее арифметическое элементов, кратных k.</summary>
  6      /// <param name="values">Одномерный массив целых чисел int, в том числе пустой.</param>
  7      /// <param name="k">Целый делитель, отличный от нуля.</param>
  8      /// <returns>Число double. При отсутствии кратных возвращается 0.</returns>
  9      /// <exception cref="ArgumentException">Делитель равен нулю или массив не передан.</exception>
~~~

XML-комментарий фиксирует договор с вызывающим кодом. Пустой массив допустим. Отсутствие массива и массив без элементов — разные случаи.

### Строки 10–13

~~~text
 10      public static double Average(int[] values, int k)
 12          ArgumentNullException.ThrowIfNull(values);
 13          if (k == 0) throw new ArgumentException("Делитель k не может быть нулём.");
~~~

Аргумент int[] уже содержит целые числа. ThrowIfNull отвергает отсутствующую ссылку. Проверка k до цикла нужна даже для пустого массива, иначе неверный делитель мог бы остаться незамеченным.

### Строки 14–15

~~~text
 14          long sum = 0;
 15          int count = 0;
~~~

Сумма long выдерживает, например, два значения 2 000 000 000. Счётчик хранит количество подходящих элементов. Длина исходного массива для деления не годится.

### Строки 16–18

~~~text
 16          foreach (int value in values)
 18              if ((long)value % k != 0) continue;
~~~

Остаток % равен нулю у кратных, включая отрицательные и ноль. Приведение к long выполняется до %, что защищает случай int.MinValue и −1. continue сразу переходит к следующему числу, пропуская обе операции накопления.

### Строки 19–21

~~~text
 19              sum += value;
 20              count++;
~~~

Для [3, 4, 6, 0] и k = 3 пары (сумма, количество) меняются так — (3,1), (3,1), (9,2), (9,3). Ноль меняет счётчик, хотя сумма та же.

### Строки 22–24

~~~text
 22          return count == 0 ? 0 : (double)sum / count;
~~~

Условный оператор вычисляет только выбранную ветвь. Если счётчик нулевой, деления нет. Для [3,6] получаем 9/2 = 4,5, потому что преобразовали сумму до деления. Приведение уже готового целого частного дало бы 4.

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
  6      readonly Label[] labels = [new() { Text = "Массив", AutoSize = true, Anchor = AnchorStyles.Left }, new() { Text = "Делитель k", AutoSize = true, Anchor = AnchorStyles.Left }];
  7      readonly TextBox[] fields = [new() { Text = "3 4 6 8 12" }, new() { Text = "3" }];
  8      readonly TextBox result = new() { Multiline = true, ReadOnly = true, BackColor = Color.White,
  9          AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
 10      readonly Button run = new() { Text = "Вычислить", AutoSize = true, Padding = new Padding(12, 4, 12, 4) };
~~~

Form1 наследует Form, sealed запрещает дальнейшее наследование. Поля readonly фиксируют ссылки на элементы управления, их текст можно менять. Подпись и поле с одинаковым индексом относятся к одному аргументу. ReadOnly у результата запрещает ручное редактирование, но код может обновлять его.

### Строки 12–24

~~~text
 12      public Form1()
 14          Text = "Среднее чисел, кратных k";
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
 34          Row(new Label { Text = "Среднее чисел, кратных k", Font = new Font("Segoe UI", 15), AutoSize = true });
 35          Row(new Label { Text = "Введи целые числа через пробел и ненулевой делитель.", AutoSize = true });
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

### Строки 57–75

~~~text
 57      void Calculate(object? sender, EventArgs e)
 59          result.Clear();
 60          result.ForeColor = Color.FromArgb(16, 94, 114);
 61          try
 63              var values = fields[0].Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
 64                  .Select(int.Parse).ToArray();
 65              int k = int.Parse(fields[1].Text);
 66              result.Text = $"Среднее = {Multiples.Average(values, k):G10}";
 68          catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
 69              or IOException or UnauthorizedAccessException or NotSupportedException)
 71              result.ForeColor = Color.DarkRed;
 72              result.Text = ex.Message;
~~~

Split с null в роли массива разделителей разбивает по пробельным символам. RemoveEmptyEntries игнорирует двойные пробелы. Select передаёт каждую часть int.Parse, ToArray запускает перечисление. Буква даст FormatException, выход за диапазон int — OverflowException. Фильтр catch с when обрабатывает перечисленные виды исключений. Неожиданные ошибки он пропускает дальше.

## Самопроверка

**Всегда ли ответ 0 означает отсутствие кратных?**

Нет. У −3 и 3 среднее тоже ноль. Чтобы различить эти ситуации, можно дополнительно вернуть количество.
