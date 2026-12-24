# 25–28 · Кусочная функция и MSTest · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[Function.cs](#functioncs) · [FunctionTests.cs](#functiontestscs) · [Program.cs](#programcs) · [Form1.cs](#form1cs) · [Самопроверка](#самопроверка)

## Function.cs

Файл в архиве — «Tasks/Function.cs».

### Строки 5–8

~~~text
  5      public static double F(double x)
  7          if (!double.IsFinite(x) || x < -10 || x > 10)
  8              throw new ArgumentOutOfRangeException(nameof(x), "Функция не определена.");
~~~

Границы −10 и 10 входят в область, поэтому отбрасываются только значения строго снаружи. IsFinite нужен и для NaN, у которого обе проверки порядка ложны. nameof(x) передаёт имя параметра в исключение.

### Строки 9–13

~~~text
  9          if (x > 0) return x * x - 1;
 10          if (x == 0) return 1;
 11          return x / Math.Sqrt(x * x + 1);
~~~

Положительная ветвь немедленно возвращает x² − 1. В нуле задано отдельное значение 1. До последней формулы доходят только отрицательные числа. Под корнем x² + 1 всегда больше нуля.

## FunctionTests.cs

Файл в архиве — «Tests/FunctionTests.cs».

### Строки 6–9

~~~text
  6  [TestClass]
  7  public class FunctionTests
  9      [DataTestMethod]
~~~

TestClass делает класс доступным для обнаружения MSTest. DataTestMethod размножает один сценарий по наборам DataRow. Пара чисел в каждой строке задаёт аргумент и заранее известный ответ.

### Строки 10–16

~~~text
 10      [DataRow(5.0, 24.0)]
 11      [DataRow(-1.5, -0.8320502943378437)]
 12      [DataRow(0.0, 1.0)]
 13      [DataRow(-10.0, -0.9950371902099892)]
 14      [DataRow(10.0, 99.0)]
 15      [DataRow(-0.001, -0.000999999500000375)]
 16      [DataRow(0.001, -0.999999)]
~~~

Проверяются обычные числа, обе границы и точки около нуля. Если вместо эталона вызвать Function.F повторно, одна и та же ошибка повторится с двух сторон и тест её пропустит.

### Строки 17–22

~~~text
 17      public void ValueInsideDomain(double x, double expected)
 19          double actual = Function.F(x);
 20          Assert.AreEqual(expected, actual, 1e-10);
~~~

Сначала считаем actual. Третий параметр AreEqual — допустимая абсолютная разница 10⁻¹⁰. При вычислении корня точное побитовое совпадение не всегда разумно требовать.

### Строки 23–28

~~~text
 23      [DataTestMethod]
 24      [DataRow(-10.001)]
 25      [DataRow(10.001)]
 26      [DataRow(-25.0)]
 27      [DataRow(124.0)]
 28      [DataRow(double.NaN)]
~~~

Здесь каждое значение должно вызвать исключение. Точки ±10,001 ловят ошибку около границ, NaN проверяет защиту, которую обычные сравнения не обеспечивают.

### Строки 29–34

~~~text
 29      public void OutsideDomain(double x)
 31          var ex = Assert.ThrowsException<ArgumentOutOfRangeException>(() => Function.F(x));
 32          StringAssert.Contains(ex.Message, "Функция не определена.");
~~~

Лямбда () => откладывает вызов до запуска проверки ThrowsException. Если вызвать метод заранее, исключение возникнет вне проверки. Возвращённый объект ex позволяет дополнительно проверить текст.

## Program.cs

Файл в архиве — «Desktop/Program.cs».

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

Файл в архиве — «Desktop/Form1.cs».

### Строки 4–11

~~~text
  4  public sealed class Form1 : Form
  6      readonly Label[] labels = [new() { Text = "Аргумент x", AutoSize = true, Anchor = AnchorStyles.Left }];
  7      readonly TextBox[] fields = [new() { Text = "-1,5" }];
  8      readonly TextBox result = new() { Multiline = true, ReadOnly = true,
  9          AccessibleName = "Результат", ScrollBars = ScrollBars.Vertical };
 10      readonly Button run = new() { Text = "Вычислить", AutoSize = true };
~~~

Form1 наследует Form, sealed запрещает дальнейшее наследование. Поля readonly фиксируют ссылки на элементы управления, их текст можно менять. Подпись и поле с одинаковым индексом относятся к одному аргументу. ReadOnly у результата запрещает ручное редактирование, но код может обновлять его.

### Строки 12–23

~~~text
 12      public Form1()
 14          Text = "Кусочная функция и MSTest";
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
 32          Row(new Label { Text = "Кусочная функция и MSTest", AutoSize = true });
 33          Row(new Label { Text = "Область определения от −10 до 10 включительно.", AutoSize = true });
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

### Строки 54–61

~~~text
 54      double Number(int index)
 56          string input = fields[index].Text.Replace(',', '.');
 57          if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
 58              && double.IsFinite(value)) return value;
 59          fields[index].Focus();
 60          throw new FormatException($"Введите число в поле «{labels[index].Text}».");
~~~

Replace нормализует запятую в точку. TryParse возвращает признак успеха и через out записывает число. InvariantCulture делает чтение независимым от настроек компьютера. IsFinite исключает NaN и бесконечности. При ошибке Focus указывает проблемное поле, throw прерывает вычисление.

### Строки 62–75

~~~text
 62      void Calculate(object? sender, EventArgs e)
 64          result.Clear();
 65          try
 67              result.Text = $"F(x) = {Function.F(Number(0)):G10}";
 69          catch (Exception ex) when (ex is ArithmeticException or FormatException or ArgumentException
 70              or IOException or UnauthorizedAccessException or NotSupportedException)
 72              result.Text = ex.Message;
~~~

Number читает вход, Function.F вычисляет ответ. Проект тестов обращается к той же функции напрямую, поэтому тесты не требуют кликов по форме. Фильтр catch с when обрабатывает перечисленные виды исключений. Неожиданные ошибки он пропускает дальше.

## Самопроверка

**Что изменится при x >= 0 в первой ветви?**

При нуле получится −1 вместо 1. Именно поэтому нужен отдельный тест в точке 0 и два теста рядом, по обе стороны.

**Зачем Contains вместо проверки всей строки?**

Среда добавляет сведения об имени аргумента. Проверяем обязательную часть сообщения, а не зависимое от среды оформление.
