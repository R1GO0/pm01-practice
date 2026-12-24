# 01–04 · Треугольник по сторонам и углам · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[Triangles.cs](#trianglescs) · [Program.cs](#programcs) · [Form1.cs](#form1cs) · [Самопроверка](#самопроверка)

## Triangles.cs

Файл в архиве — «Triangles.cs».

### Строки 5–6

~~~text
  5      static double Radians(double degrees) => degrees * Math.PI / 180;
~~~

В Math.Sin и Math.Cos аргумент измеряется в радианах. 180° соответствуют π, поэтому 90 × π / 180 = π/2. Выражение после => возвращается без отдельного return.

### Строки 7–13

~~~text
  7      static void CheckLengths(params double[] sides)
  9          if (sides.Any(x => !double.IsFinite(x) || x <= 0))
 10              throw new ArgumentException("Данные не корректны! Длины должны быть больше нуля.");
 13      // 1–4, а. Угол gamma лежит между сторонами a и b.
~~~

params принимает одну или две длины. Any ищет хотя бы одну неконечную либо неположительную. Проверка останавливается на первой ошибке. Углы проверяются отдельно, потому что у них есть верхняя граница.

### Строки 14–18

~~~text
 14      public static (double Area, double Perimeter) TwoSides(double a, double b, double gamma)
 16          CheckLengths(a, b);
 17          if (!(gamma > 0 && gamma < 180))
 18              throw new ArgumentException("Угол должен быть больше 0° и меньше 180°.");
~~~

Метод возвращает именованную пару double. Угол между сторонами лежит строго между 0 и 180. Отрицание всего условия отбрасывает также NaN.

### Строки 19–24

~~~text
 19          double g = Radians(gamma);
 20          double c = Math.Sqrt(a * a + b * b - 2 * a * b * Math.Cos(g));
 21          return (a * b * Math.Sin(g) / 2, a + b + c);
 24      // 1–4, б. Сторона c соединяет вершины с углами alpha и beta.
~~~

По теореме косинусов c² = a² + b² − 2ab cos gamma. Корень возвращает длину. Для 3, 4 и 90° косинус почти ноль, c ≈ 5. Высота равна b sin gamma, отсюда S = 6, P = 12.

### Строки 25–29

~~~text
 25      public static (double Area, double Perimeter) TwoAngles(double c, double alpha, double beta)
 27          CheckLengths(c);
 28          if (!(alpha > 0 && beta > 0 && alpha + beta < 180))
 29              throw new ArgumentException("Нужны два положительных угла с суммой меньше 180°.");
~~~

Во втором режиме известна сторона c между вершинами alpha и beta. При сумме 180° для третьего угла осталось бы 0°, деление на его синус невозможно.

### Строки 30–35

~~~text
 30          double g = Radians(180 - alpha - beta);
 31          double a = c * Math.Sin(Radians(alpha)) / Math.Sin(g);
 32          double b = c * Math.Sin(Radians(beta)) / Math.Sin(g);
 33          return (a * b * Math.Sin(g) / 2, a + b + c);
~~~

Сначала находим третий угол в градусах, потом переводим в радианы. По теореме синусов a/sin alpha = c/sin gamma. В числителях перевод нужен отдельно. При c = 6 и двух углах по 60° все стороны равны 6, P = 18, S = 9√3.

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
  6      readonly Label[] labels = [new() { Text = "Сторона a", AutoSize = true, Anchor = AnchorStyles.Left }, new() { Text = "Сторона b", AutoSize = true, Anchor = AnchorStyles.Left }, new() { Text = "Угол gamma", AutoSize = true, Anchor = AnchorStyles.Left }];
  7      readonly TextBox[] fields = [new() { Text = "3" }, new() { Text = "4" }, new() { Text = "90" }];
  8      readonly TextBox result = new() { Multiline = true, ReadOnly = true,
  9          AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
 10      readonly Button run = new() { Text = "Вычислить", AutoSize = true };
 11      readonly ComboBox mode = new() { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Способ расчёта" };
~~~

Form1 наследует Form, sealed запрещает дальнейшее наследование. Поля readonly фиксируют ссылки на элементы управления, их текст можно менять. Подпись и поле с одинаковым индексом относятся к одному аргументу. ReadOnly у результата запрещает ручное редактирование, но код может обновлять его.

### Строки 12–23

~~~text
 13      public Form1()
 15          Text = "Треугольник по сторонам и углам";
 16          ClientSize = new Size(640, 512);
 17          MinimumSize = new Size(480, 368);
 18          StartPosition = FormStartPosition.CenterScreen;
 19          var grid = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Fill,
 20              AutoScroll = true };
 21          grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
 22          grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
 23          Controls.Add(grid);
~~~

Конструктор собирает окно один раз. ClientSize относится к рабочей области. DockStyle.Fill занимает выделенную область. Первая колонка подстраивается под подписи, вторая забирает оставшуюся ширину. Controls.Add подключает созданный объект к родительскому контейнеру.

### Строки 24–34

~~~text
 24          int row = 0;
 25          void Row(Control control, bool fill = false)
 27              grid.RowCount = row + 1;
 28              grid.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
 29              control.Dock = DockStyle.Fill;
 30              grid.Controls.Add(control, 0, row++);
 31              grid.SetColumnSpan(control, 2);
 33          Row(new Label { Text = "Треугольник по сторонам и углам", AutoSize = true });
 34          Row(new Label { Text = "Углы вводятся в градусах.", AutoSize = true });
~~~

Локальная функция Row видит grid и row из конструктора. Необязательный fill управляет высотой. row++ передаёт текущий индекс и только затем увеличивает его. SetColumnSpan позволяет заголовку или результату занять обе колонки.

### Строки 35–48

~~~text
 35          mode.Items.AddRange(["Две стороны и угол между ними", "Сторона и два прилежащих угла"]);
 36          mode.SelectedIndex = 0;
 37          mode.SelectedIndexChanged += (_, _) =>
 39              string[] names = mode.SelectedIndex == 0 ? ["Сторона a", "Сторона b", "Угол gamma"] : ["Сторона c", "Угол alpha", "Угол beta"];
 40              string[] example = mode.SelectedIndex == 0 ? ["3", "4", "90"] : ["6", "60", "60"];
 41              for (int i = 0; i < fields.Length; i++)
 43                  labels[i].Text = fields[i].AccessibleName = names[i];
 44                  fields[i].Text = example[i];
 46              result.Clear();
 48          Row(mode);
~~~

При смене режима меняются сразу подписи, доступные имена и примеры. Условный оператор выбирает один массив. Индексы остаются теми же, а смысл трёх значений меняется. Старый результат очищается.

### Строки 49–61

~~~text
 49          for (int i = 0; i < fields.Length; i++)
 51              grid.RowCount = row + 1;
 52              grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
 53              fields[i].AccessibleName = labels[i].Text;
 54              fields[i].Dock = DockStyle.Fill;
 55              fields[i].TextChanged += (_, _) => result.Clear();
 56              grid.Controls.Add(labels[i], 0, row);
 57              grid.Controls.Add(fields[i], 1, row++);
 59          var actions = new FlowLayoutPanel { AutoSize = true };
 60          actions.Controls.Add(run);
~~~

Цикл привязывает поля к строкам. TextChanged очищает старый результат. Два _ в лямбде означают, что отправитель и аргументы события не используются. Обработчик выполнится позже, при изменении текста.

### Строки 62–67

~~~text
 62          run.Click += Calculate;
 63          AcceptButton = run;
 64          Row(actions);
 65          Row(result, true);
~~~

Click += Calculate регистрирует метод без немедленного вызова. AcceptButton позволяет Enter запустить то же действие. Отдельно передавать значения при подписке не надо, обработчик прочитает их в момент нажатия.

### Строки 68–75

~~~text
 68      double Number(int index)
 70          string input = fields[index].Text.Replace(',', '.');
 71          if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
 72              && double.IsFinite(value)) return value;
 73          fields[index].Focus();
 74          throw new FormatException($"Введите число в поле «{labels[index].Text}».");
~~~

Replace нормализует запятую в точку. TryParse возвращает признак успеха и через out записывает число. InvariantCulture делает чтение независимым от настроек компьютера. IsFinite исключает NaN и бесконечности. При ошибке Focus указывает проблемное поле, throw прерывает вычисление.

### Строки 76–92

~~~text
 76      void Calculate(object? sender, EventArgs e)
 78          result.Clear();
 79          try
 81              var (s, p) = mode.SelectedIndex == 0
 82                  ? Triangles.TwoSides(Number(0), Number(1), Number(2))
 83                  : Triangles.TwoAngles(Number(0), Number(1), Number(2));
 84              result.Text = $"Площадь S = {s:G10}\r\nПериметр P = {p:G10}";
 86          catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
 87              or IOException or UnauthorizedAccessException or NotSupportedException)
 89              result.Text = ex.Message;
~~~

По индексу режима вызывается только один из двух методов. var (s,p) распаковывает пару в порядке возврата. G10 ограничивает число значащих цифр при показе. Фильтр catch с when обрабатывает перечисленные виды исключений. Неожиданные ошибки он пропускает дальше.

## Самопроверка

**Почему в двух методах одна формула площади?**

После восстановления недостающих величин оба метода знают стороны a, b и заключённый между ними угол gamma. Исходные данные разные, заключительный шаг одинаков.
