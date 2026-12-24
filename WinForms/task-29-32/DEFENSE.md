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

Для x = 1,5 первые члены 0,5, −0,125, 0,0416667. При epsilon = 0,2 первая разность по модулю 0,625, вторая ≈ 0,16667. Останавливаемся на третьем члене с суммой ≈ 0,41667. Это критерий по соседним членам.

### Строки 28–33

~~~text
 28                  return (sum, Math.Log(x), k + 1);
 29              term = next;
 31          throw new ArgumentException("Превышен лимит в 5 млн членов. Увеличьте epsilon.");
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
  6      readonly Label[] labels = [new() { Text = "Аргумент x", AutoSize = true, Anchor = AnchorStyles.Left }, new() { Text = "Точность epsilon", AutoSize = true, Anchor = AnchorStyles.Left }];
  7      readonly TextBox[] fields = [new() { Text = "1,7" }, new() { Text = "0,001" }];
  8      readonly TextBox result = new() { Multiline = true, ReadOnly = true,
  9          AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
 10      readonly Button run = new() { Text = "Вычислить", AutoSize = true };
~~~

Form1 наследует Form, sealed запрещает дальнейшее наследование. Поля readonly фиксируют ссылки на элементы управления, их текст можно менять. Подпись и поле с одинаковым индексом относятся к одному аргументу. ReadOnly у результата запрещает ручное редактирование, но код может обновлять его.

### Строки 12–23

~~~text
 12      public Form1()
 14          Text = "Логарифм рядом";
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
 32          Row(new Label { Text = "Логарифм рядом", AutoSize = true });
 33          Row(new Label { Text = "Условия для расчёта    x ≥ 1    и    0 < epsilon < 1", AutoSize = true });
~~~

Локальная функция Row видит grid и row из конструктора. Необязательный fill управляет высотой. row++ передаёт текущий индекс и только затем увеличивает его. SetColumnSpan позволяет заголовку или результату занять обе колонки.

### Строки 34–44

~~~text
 35          for (int i = 0; i < fields.Length; i++)
 37              grid.RowCount = row + 1;
 38              grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
 39              fields[i].AccessibleName = labels[i].Text;
 40              fields[i].Dock = DockStyle.Fill;
 41              fields[i].TextChanged += (_, _) => result.Clear();
 42              grid.Controls.Add(labels[i], 0, row);
 43              grid.Controls.Add(fields[i], 1, row++);
~~~

Цикл привязывает поля к строкам. TextChanged очищает старый результат. Два _ в лямбде означают, что отправитель и аргументы события не используются. Обработчик выполнится позже, при изменении текста.

### Строки 45–52

~~~text
 45          var actions = new FlowLayoutPanel { AutoSize = true };
 46          actions.Controls.Add(run);
 47          foreach (var field in fields)
 49              field.TextChanged += (_, _) => run.Enabled = fields.All(f => !string.IsNullOrWhiteSpace(f.Text));
 50              field.KeyPress += Filter;
 52          run.Click += Calculate;
~~~

All проверяет сразу все поля. Кнопка активна только при заполненных полях. Это проверка наличия текста, правильность числа ещё не установлена. KeyPress фильтрует клавиши, но вставку и программную замену всё равно проверяет Number.

### Строки 53–57

~~~text
 53          AcceptButton = run;
 54          Row(actions);
 55          Row(result, true);
~~~

Click += Calculate регистрирует метод без немедленного вызова. AcceptButton позволяет Enter запустить то же действие. Отдельно передавать значения при подписке не надо, обработчик прочитает их в момент нажатия.

### Строки 58–66

~~~text
 58      double Number(int index)
 60          string input = fields[index].Text.Replace(',', '.');
 61          if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
 62              && double.IsFinite(value)) return value;
 63          fields[index].Focus();
 64          throw new FormatException($"Введите число в поле «{labels[index].Text}».");
~~~

Replace нормализует запятую в точку. TryParse возвращает признак успеха и через out записывает число. InvariantCulture делает чтение независимым от настроек компьютера. IsFinite исключает NaN и бесконечности. При ошибке Focus указывает проблемное поле, throw прерывает вычисление.

### Строки 67–75

~~~text
 67      void Filter(object? sender, KeyPressEventArgs e)
 69          if (char.IsControl(e.KeyChar)) return;
 70          var box = (TextBox)sender!;
 71          if (e.KeyChar == '.') e.KeyChar = ',';
 72          string rest = box.Text.Remove(box.SelectionStart, box.SelectionLength);
 73          e.Handled = !char.IsAsciiDigit(e.KeyChar) && !(e.KeyChar == ',' && !rest.Contains(','));
~~~

Управляющие клавиши пропускаются ради Backspace. sender! означает уверенность разработчика в ненулевом источнике, а приведение к TextBox даёт выделение. Remove моделирует замену выделенного фрагмента. Если выделить старую запятую, новую вводить можно. Handled = true блокирует неподходящий символ.

### Строки 76–90

~~~text
 76      void Calculate(object? sender, EventArgs e)
 78          result.Clear();
 79          try
 81              var (sum, exact, count) = LogSeries.Calculate(Number(0), Number(1));
 82              result.Text = $"Сумма = {sum:F10}\r\nln(x) = {exact:F10}\r\nЧленов ряда = {count}\r\nАбсолютная ошибка = {Math.Abs(sum - exact):G5}";
 84          catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
 85              or IOException or UnauthorizedAccessException or NotSupportedException)
 87              result.Text = ex.Message;
~~~

Кортеж распаковывается в сумму, эталон и количество слагаемых. F10 показывает десять знаков после разделителя. G5 ограничивает показ абсолютного отклонения пятью значащими цифрами. Эта ошибка отлична от критерия остановки ряда. Фильтр catch с when обрабатывает перечисленные виды исключений. Неожиданные ошибки он пропускает дальше.

### Строки 91–137

~~~text
 91      internal void Check()
 93          try
 95              run.PerformClick();
 96              if (!result.Text.Contains("Членов ряда = 15")) throw new Exception(result.Text);
 97              var dot = new KeyPressEventArgs('.');
 98              fields[0].Text = "1";
 99              Filter(fields[0], dot);
100              if (dot.Handled || dot.KeyChar != ',') throw new Exception("Замена точки");
101              fields[0].Text = "1,7";
102              fields[0].SelectionLength = 0;
103              foreach (char key in new[] { 'а', '-', ',', '.' })
105                  var invalid = new KeyPressEventArgs(key);
106                  Filter(fields[0], invalid);
107                  if (!invalid.Handled) throw new Exception($"Пропущен символ {key}");
109              var erase = new KeyPressEventArgs('\b');
110              Filter(fields[0], erase);
111              if (erase.Handled) throw new Exception("Backspace заблокирован");
112              fields[1].Clear();
113              if (run.Enabled || result.Text != "") throw new Exception("Пустое поле");
114              fields[1].Text = "0,000001";
115              run.PerformClick();
116              if (!result.Text.Contains("Членов ряда = 32")) throw new Exception(result.Text);
117              fields[1].Text = "1,5";
118              run.PerformClick();
119              if (!result.Text.Contains("Точность") || result.Text.Contains("Сумма")) throw new Exception(result.Text);
120              fields[1].Text = "0,001";
121              fields[0].Text = "-0,45";
122              run.PerformClick();
123              if (!result.Text.Contains("x ≥ 1")) throw new Exception(result.Text);
124              fields[0].Text = "1";
125              run.PerformClick();
126              if (!result.Text.Contains("Членов ряда = 2")) throw new Exception(result.Text);
127              foreach (var eps in new[] { "0", "1" })
129                  fields[1].Text = eps;
130                  run.PerformClick();
131                  if (!result.Text.Contains("Точность")) throw new Exception(result.Text);
134          catch (Exception ex) { Console.Error.WriteLine(ex); Environment.ExitCode = 1; }
135          finally { Close(); }
~~~

PerformClick проходит реальный путь события. Подставленные KeyPressEventArgs проверяют фильтр без физической клавиатуры. Проверяются поведение при пустом поле, два значения точности, нижняя граница x и ошибки. finally закрывает форму даже при провале теста.

## Самопроверка

**Зачем корни, если можно просто подставить 3?**

При x = 3 исходное t = 2. Величины 2^k/k не стремятся к нулю, такой ряд не сойдётся. Для x = 1 напротив оба первых члена нулевые, метод вернёт 0 за два члена.
