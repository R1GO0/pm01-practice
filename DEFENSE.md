# 29–32 · Логарифм рядом и протокол испытаний · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[LogSeries.cs](#logseriescs) · [Program.cs](#programcs) · [Form1.cs](#form1cs) · [Самопроверка](#самопроверка)

## LogSeries.cs

Файл в архиве — «LogSeries.cs».

### Строки 5–11

~~~text
  5      public static (double Sum, double Reference, int Count) Calculate(double x, double epsilon)
  7          if (!double.IsFinite(x) || x < 1)
  8              throw new ArgumentException("Допустимы значения x ≥ 1.");
  9          if (!(epsilon > 0 && epsilon < 1))
 10              throw new ArgumentException("Точность должна быть больше 0 и меньше 1.");
~~~

Метод возвращает приближение, библиотечный эталон и число членов. Реальный логарифм существует и при 0 < x < 1, но задание ограничивает вход. Проверка точности требует строгого интервала (0,1).

### Строки 12–18

~~~text
 12          // При x > 2 исходный ряд расходится. ln(x) = 2^m · ln(корень степени 2^m из x).
 13          double y = x, factor = 1;
 14          while (y > 1.8)
 16              y = Math.Sqrt(y);
 17              factor *= 2;
~~~

Инвариант цикла — factor × ln(y) = ln(x). Каждый корень делит логарифм пополам, удвоение множителя компенсирует это. Для 16 получаем (4,2), (2,4), (√2,8). Порог 1,8 выбран для ускорения сходимости.

### Строки 19–21

~~~text
 19          double t = y - 1;
 20          double term = factor * t;
 21          double sum = term;
~~~

t = y − 1 лежит от 0 до 0,8. Ряд начинается t − t²/2 + t³/3. Множитель уже включён в первое слагаемое и автоматически переносится в остальные. Сумма начинается с первого члена.

### Строки 22–24

~~~text
 22          for (int k = 1; k < 5_000_000; k++)
 24              double next = -term * t * k / (k + 1);
~~~

Если term = factor × (−1)^(k+1) × t^k/k, то для следующего члена меняем знак, домножаем на t и заменяем знаменатель k на k+1. Отсюда множитель −t × k/(k+1). Деление вещественное, потому что term уже double.

### Строки 25–27

~~~text
 25              sum += next;
 26              // Сравниваем два слагаемых, как в задании. Оба уже включены в сумму.
 27              if (Math.Abs(next - term) < epsilon)
~~~

Для x = 1,5 первые члены 0,5, −0,125, 0,0416667. При ε = 0,2 первая разность по модулю 0,625, вторая ≈ 0,16667. Останавливаемся на третьем члене с суммой ≈ 0,41667. Это критерий по соседним членам.

### Строки 28–33

~~~text
 28                  return (sum, Math.Log(x), k + 1);
 29              term = next;
 31          throw new ArgumentException("Превышен лимит в 5 млн членов. Увеличьте ε.");
~~~

k + 1 учитывает уже прибавленный next. Math.Log используется только для сравнения. term обновляется после проверки, иначе next − term сразу стал бы нулём. Предел итераций защищает от слишком долгой работы.

## Program.cs

Файл в архиве — «Program.cs».

### Строки 5–8

~~~text
  5      [STAThread]
  6      static void Main(string[] args)
  8          CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
~~~

[STAThread] задаёт однопоточную модель COM для главного потока Windows Forms. Это важно для системных диалогов и буфера обмена. Атрибут не запрещает программе создавать другие потоки. Main — точка входа. CurrentCulture задаёт привычное русское форматирование чисел. Явная InvariantCulture при разборе имеет приоритет над текущей культурой.

### Строки 9–14

~~~text
  9          ApplicationConfiguration.Initialize();
 10          using var form = new Form1();
 11          if (args.Contains("--check")) form.Shown += (_, _) => form.Check();
 12          Application.Run(form);
~~~

Initialize настраивает приложение до создания окна. Application.Run запускает цикл обработки сообщений. Он вызывает обработчики при действиях пользователя и завершается при закрытии главной формы. using освобождает окно. Аргумент --check подписывает самопроверку на Shown, когда элементы уже доступны. Без аргумента идёт обычная работа.

## Form1.cs

Файл в архиве — «Form1.cs».

### Строки 4–11

~~~text
  4  public sealed class Form1 : Form
  6      readonly Label[] labels = [new() { Text = "Аргумент x", AutoSize = true, Anchor = AnchorStyles.Left }, new() { Text = "Точность ε", AutoSize = true, Anchor = AnchorStyles.Left }];
  7      readonly TextBox[] fields = [new() { Text = "1,7" }, new() { Text = "0,001" }];
  8      readonly TextBox result = new() { Multiline = true, ReadOnly = true, BackColor = Color.White,
  9          AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
 10      readonly Button run = new() { Text = "Вычислить", AutoSize = true, Padding = new Padding(12, 4, 12, 4) };
~~~

Form1 наследует Form, sealed запрещает дальнейшее наследование. Поля readonly фиксируют ссылки на элементы управления, их текст можно менять. Подпись и поле с одинаковым индексом относятся к одному аргументу. ReadOnly у результата запрещает ручное редактирование, но код может обновлять его.

### Строки 12–24

~~~text
 12      public Form1()
 14          Text = "Логарифм рядом";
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
 34          Row(new Label { Text = "Логарифм рядом", Font = new Font("Segoe UI", 15), AutoSize = true });
 35          Row(new Label { Text = "Условия для расчёта    x ≥ 1    и    0 < ε < 1", AutoSize = true });
~~~

Локальная функция Row видит grid и row из конструктора. Необязательный fill управляет высотой. row++ передаёт текущий индекс и только затем увеличивает его. SetColumnSpan позволяет заголовку или результату занять обе колонки.

### Строки 36–47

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
~~~

Цикл привязывает поля к строкам. TextChanged очищает старый результат. Два _ в лямбде означают, что отправитель и аргументы события не используются. Обработчик выполнится позже, при изменении текста.

### Строки 48–55

~~~text
 48          var actions = new FlowLayoutPanel { AutoSize = true };
 49          actions.Controls.Add(run);
 50          foreach (var field in fields)
 52              field.TextChanged += (_, _) => run.Enabled = fields.All(f => !string.IsNullOrWhiteSpace(f.Text));
 53              field.KeyPress += Filter;
 55          run.Click += Calculate;
~~~

All проверяет сразу все поля. Кнопка активна только при заполненных полях. Это проверка наличия текста, правильность числа ещё не установлена. KeyPress фильтрует клавиши, но вставку и программную замену всё равно проверяет Number.

### Строки 56–60

~~~text
 56          AcceptButton = run;
 57          Row(actions);
 58          Row(result, true);
~~~

Click += Calculate регистрирует метод без немедленного вызова. AcceptButton позволяет Enter запустить то же действие. Отдельно передавать значения при подписке не надо, обработчик прочитает их в момент нажатия.

### Строки 61–69

~~~text
 61      double Number(int index)
 63          string input = fields[index].Text.Replace(',', '.');
 64          if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
 65              && double.IsFinite(value)) return value;
 66          fields[index].Focus();
 67          throw new FormatException($"Введите число в поле «{labels[index].Text}».");
~~~

Replace нормализует запятую в точку. TryParse возвращает признак успеха и через out записывает число. InvariantCulture делает чтение независимым от настроек компьютера. IsFinite исключает NaN и бесконечности. При ошибке Focus указывает проблемное поле, throw прерывает вычисление.

### Строки 70–78

~~~text
 70      void Filter(object? sender, KeyPressEventArgs e)
 72          if (char.IsControl(e.KeyChar)) return;
 73          var box = (TextBox)sender!;
 74          if (e.KeyChar == '.') e.KeyChar = ',';
 75          string rest = box.Text.Remove(box.SelectionStart, box.SelectionLength);
 76          e.Handled = !char.IsAsciiDigit(e.KeyChar) && !(e.KeyChar == ',' && !rest.Contains(','));
~~~

Управляющие клавиши пропускаются ради Backspace. sender! означает уверенность разработчика в ненулевом источнике, а приведение к TextBox даёт выделение. Remove моделирует замену выделенного фрагмента. Если выделить старую запятую, новую вводить можно. Handled = true блокирует неподходящий символ.

### Строки 79–95

~~~text
 79      void Calculate(object? sender, EventArgs e)
 81          result.Clear();
 82          result.ForeColor = Color.FromArgb(16, 94, 114);
 83          try
 85              var (sum, exact, count) = LogSeries.Calculate(Number(0), Number(1));
 86              result.Text = $"Сумма = {sum:F10}\r\nln(x) = {exact:F10}\r\nЧленов ряда = {count}\r\nАбсолютная ошибка = {Math.Abs(sum - exact):G5}";
 88          catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
 89              or IOException or UnauthorizedAccessException or NotSupportedException)
 91              result.ForeColor = Color.DarkRed;
 92              result.Text = ex.Message;
~~~

Кортеж распаковывается в сумму, эталон и количество слагаемых. F10 показывает десять знаков после разделителя. G5 ограничивает показ абсолютного отклонения пятью значащими цифрами. Эта ошибка отлична от критерия остановки ряда. Фильтр catch с when обрабатывает перечисленные виды исключений. Неожиданные ошибки он пропускает дальше.

### Строки 96–142

~~~text
 96      internal void Check()
 98          try
100              run.PerformClick();
101              if (!result.Text.Contains("Членов ряда = 15")) throw new Exception(result.Text);
102              var dot = new KeyPressEventArgs('.');
103              fields[0].Text = "1";
104              Filter(fields[0], dot);
105              if (dot.Handled || dot.KeyChar != ',') throw new Exception("Замена точки");
106              fields[0].Text = "1,7";
107              fields[0].SelectionLength = 0;
108              foreach (char key in new[] { 'а', '-', ',', '.' })
110                  var invalid = new KeyPressEventArgs(key);
111                  Filter(fields[0], invalid);
112                  if (!invalid.Handled) throw new Exception($"Пропущен символ {key}");
114              var erase = new KeyPressEventArgs('\b');
115              Filter(fields[0], erase);
116              if (erase.Handled) throw new Exception("Backspace заблокирован");
117              fields[1].Clear();
118              if (run.Enabled || result.Text != "") throw new Exception("Пустое поле");
119              fields[1].Text = "0,000001";
120              run.PerformClick();
121              if (!result.Text.Contains("Членов ряда = 32")) throw new Exception(result.Text);
122              fields[1].Text = "1,5";
123              run.PerformClick();
124              if (!result.Text.Contains("Точность") || result.Text.Contains("Сумма")) throw new Exception(result.Text);
125              fields[1].Text = "0,001";
126              fields[0].Text = "-0,45";
127              run.PerformClick();
128              if (!result.Text.Contains("x ≥ 1")) throw new Exception(result.Text);
129              fields[0].Text = "1";
130              run.PerformClick();
131              if (!result.Text.Contains("Членов ряда = 2")) throw new Exception(result.Text);
132              foreach (var eps in new[] { "0", "1" })
134                  fields[1].Text = eps;
135                  run.PerformClick();
136                  if (!result.Text.Contains("Точность")) throw new Exception(result.Text);
139          catch (Exception ex) { Console.Error.WriteLine(ex); Environment.ExitCode = 1; }
140          finally { Close(); }
~~~

PerformClick проходит реальный путь события. Подставленные KeyPressEventArgs проверяют фильтр без физической клавиатуры. Проверяются поведение при пустом поле, два значения точности, нижняя граница x и ошибки. finally закрывает форму даже при провале теста.

## Самопроверка

**Зачем корни, если можно просто подставить 3?**

При x = 3 исходное t = 2. Величины 2^k/k не стремятся к нулю, такой ряд не сойдётся. Для x = 1 напротив оба первых члена нулевые, метод вернёт 0 за два члена.
