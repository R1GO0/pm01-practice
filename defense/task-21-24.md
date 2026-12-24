# Варианты 21–24 · Тесты по потоку управления · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[Triangles.cs](#trianglescs) · [Form1.cs](#form1cs) · [Program.cs](#programcs) · [Самопроверка](#самопроверка)

## Triangles.cs

Файл в архиве — «Triangles.cs».

### Строки 3–4

~~~text
  3  public static class Triangles
~~~

static означает, что объект треугольника создавать не надо. Heron получает все данные параметрами, поэтому следующий расчёт не зависит от предыдущего.

### Строки 5–6

~~~text
  5      static void CheckLengths(params double[] sides)
~~~

params собирает аргументы в массив double[]. Можно написать CheckLengths(a,b,c) без ручного new double[]. void у проверки означает, что успех позволяет продолжить работу, а отказ выражается исключением.

### Строка 7

~~~text
  7          if (sides.Any(x => !double.IsFinite(x) || x <= 0))
~~~

Any перебирает стороны до первой ошибки. В x => … переменная x обозначает одну сторону. ! разворачивает результат IsFinite. Оператор || пропускает правую часть, если левая уже истинна. Одного x <= 0 мало, потому что сравнение NaN с нулём ложно. Бесконечность тоже исключаем.

### Строки 8–11

~~~text
  8              throw new ArgumentException("Данные не корректны! Длины должны быть больше нуля.");
 11      // 21–24. Условия записаны отдельно для составления таблицы путей.
~~~

throw прерывает выполнение и передаёт ошибку ближайшему подходящему catch. Возвращать 0 было бы опасно — вызывающий код показал бы вырожденный треугольник как успешный расчёт.

### Строки 12–13

~~~text
 12      public static double Heron(double a, double b, double c)
~~~

public открывает метод форме. double до имени задаёт тип результата. a, b, c передаются по значению. Вызов с 3, 4, 5 не изменит поля формы.

### Строка 14

~~~text
 14          CheckLengths(a, b, c);
~~~

Сначала проверяю сами длины. Для −1, 2, 3 одновременно нарушено и неравенство, но пользователь увидит более точную причину — отрицательную сторону.

### Строка 15

~~~text
 15          if (a + b <= c) throw new ArgumentException("Треугольник нельзя построить! a + b ≤ c");
~~~

Для 1, 2, 3 получается 3 <= 3. Равенство тоже ошибка, потому что вершины лежат на прямой. Замена <= на < пропустит этот случай, и корень из нуля даст 0.

### Строка 16

~~~text
 16          if (a + c <= b) throw new ArgumentException("Треугольник нельзя построить! a + c ≤ b");
~~~

Здесь наибольшей может быть b. Набор 1, 3, 2 проходит первую проверку и останавливается здесь. Без сортировки нельзя предположить, что максимальная сторона стоит последней.

### Строка 17

~~~text
 17          if (b + c <= a) throw new ArgumentException("Треугольник нельзя построить! b + c ≤ a");
~~~

Для 3, 1, 2 первые две проверки ложны, третья истинна. Условия специально разделены, чтобы назвать конкретный путь отказа. Одно общее условие через || тоже могло бы отвергать те же тройки.

### Строка 18

~~~text
 18          double p = (a + b + c) / 2;
~~~

p — полупериметр. Все слагаемые типа double, поэтому 2 приводится к double. Для 2, 2, 3 остаётся 3,5. При целочисленном делении получилась бы 3 и неверная нулевая площадь.

### Строки 19–21

~~~text
 19          return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
~~~

Для 3, 4, 5 получаем p = 6, под корнем 6 × 3 × 2 × 1 = 36, площадь 6 квадратных единиц. Для 6, 3, 7 получается √80 ≈ 8,94. Очень большие числа могут переполнить double даже при корректных сторонах.

## Form1.cs

Файл в архиве — «Form1.cs».

### Строки 5–11

~~~text
  5  public class Form1 : Form
  7      readonly TextBox a = new() { Text = "6" };
  8      readonly TextBox b = new() { Text = "3" };
  9      readonly TextBox c = new() { Text = "7" };
 10      readonly Label answer = new() { AutoSize = true, AccessibleName = "Результат" };
~~~

Двоеточие задаёт наследование от Form. Поэтому есть Controls, AcceptButton и события окна. Поля readonly хранят ссылки на те же элементы при каждом клике. Менять a.Text разрешено, заменить поле a новым TextBox после конструктора нельзя.

### Строки 12–18

~~~text
 12      public Form1()
 14          Text = "Площадь треугольника по трём сторонам";
 15          Font = new Font("Segoe UI", 11);
 16          ClientSize = new Size(520, 360);
 17          MinimumSize = new Size(420, 356);
 18          StartPosition = FormStartPosition.CenterScreen;
~~~

Конструктор создаёт интерфейс один раз при new Form1(). ClientSize задаёт рабочую область, MinimumSize ограничивает всё окно. Здесь вычислений ещё нет.

### Строки 19–26

~~~text
 19          var grid = new TableLayoutPanel
 21              ColumnCount = 2, RowCount = 6, Dock = DockStyle.Fill,
 22              Padding = new Padding(20), AutoScroll = true
 24          grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
 25          grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
 26          Controls.Add(grid);
~~~

Таблица занимает доступную площадь. Первый столбец подстраивается под подписи, второй получает 100% оставшегося места. AutoScroll даёт доступ к содержимому при нехватке места.

### Строки 27–33

~~~text
 27          var title = new Label { Text = "Формула Герона", AutoSize = true,
 28              Font = new Font("Segoe UI", 15), Margin = new Padding(4, 0, 4, 12) };
 29          grid.Controls.Add(title, 0, 0);
 30          grid.SetColumnSpan(title, 2);
 31          AddField(a, "Сторона a", 1);
 32          AddField(b, "Сторона b", 2);
 33          AddField(c, "Сторона c", 3);
~~~

Нумерация с нуля. Заголовок начинается в столбце 0, строке 0. SetColumnSpan растягивает его на обе колонки. Три вызова AddField передают уже созданные поля и разные номера строк.

### Строки 34–41

~~~text
 34          var button = new Button { Text = "Вычислить площадь", AutoSize = true,
 35              Padding = new Padding(12, 4, 12, 4), Margin = new Padding(4, 12, 4, 12) };
 36          button.Click += Calculate;
 37          grid.Controls.Add(button, 1, 4);
 38          AcceptButton = button;
 39          grid.Controls.Add(answer, 0, 5);
 40          grid.SetColumnSpan(answer, 2);
~~~

Подписка += передаёт ссылку на Calculate. Скобки означали бы немедленный вызов, а нужен вызов позже, по событию. AcceptButton связывает Enter с той же кнопкой. Ответ занимает последнюю строку.

### Строки 42–46

~~~text
 42          void AddField(TextBox input, string name, int row)
 44              input.AccessibleName = name;
 45              input.Dock = DockStyle.Fill;
 46              input.Margin = new Padding(4, 6, 4, 6);
~~~

AddField — локальная функция конструктора. Она видит grid из внешней области и получает ссылку на конкретное поле. AccessibleName здесь служит ещё и именем в тексте ошибки.

### Строки 47–53

~~~text
 47              input.TextChanged += (_, _) => answer.Text = "";
 48              grid.Controls.Add(new Label { Text = name, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
 49              grid.Controls.Add(input, 1, row);
 53      // Шаг 1. Ввод с точкой или запятой.
~~~

Оба _ означают неиспользуемые параметры события. После правки поля стираем старую площадь. Без подписки после изменения 5 на 50 оставался бы убедительный, но устаревший результат.

### Строки 54–55

~~~text
 54      static double Read(TextBox field)
~~~

Read принимает TextBox, чтобы можно было вернуть фокус именно ошибочному полю. Replace создаёт строку с точкой и не переписывает текст на экране.

### Строки 56–57

~~~text
 56          if (double.TryParse(field.Text.Replace(',', '.'), NumberStyles.Float,
 57              CultureInfo.InvariantCulture, out double value)) return value;
~~~

TryParse возвращает признак успеха, а само число записывает через out. NumberStyles.Float допускает знак и экспоненту, InvariantCulture фиксирует точку. Поэтому 3,2 и 3.2 дают одно значение. Два разделителя не пройдут.

### Строки 58–62

~~~text
 58          field.Focus();
 59          field.SelectAll();
 60          throw new FormatException($"Не удалось прочитать число в поле «{field.AccessibleName}».");
~~~

При неудаче Focus возвращает курсор, SelectAll выделяет содержимое для замены. Исключение не даёт использовать ноль, который TryParse записывает при неудаче.

### Строки 63–67

~~~text
 63      void Calculate(object? sender, EventArgs e)
 65          try
 67              // Шаги 2–6 описаны в Triangles.cs.
~~~

object? допускает отсутствие отправителя. EventArgs соответствует типу Click. Здесь данные берутся из полей формы, поэтому sender и e не нужны.

### Строки 68–71

~~~text
 68              double area = Triangles.Heron(Read(a), Read(b), Read(c));
 69              answer.ForeColor = Color.FromArgb(16, 94, 114);
 70              answer.Text = $"Площадь S = {area:F2}";
~~~

Аргументы вычисляются слева направо. При вводе 3, «abc», 5 вызов Read(b) прервётся, Read(c) и Heron не выполнятся. F2 округляет только видимый ответ до двух знаков.

### Строки 72–78

~~~text
 72          catch (Exception ex) when (ex is FormatException or ArgumentException)
 74              answer.ForeColor = Color.DarkRed;
 75              answer.Text = ex.Message;
~~~

when ограничивает перехват ожидаемыми ошибками текста и геометрии. Неожиданная ошибка программы продолжит распространяться. ex.Message берётся из конкретного throw.

## Program.cs

Файл в архиве — «Program.cs».

### Строки 5–10

~~~text
  5  internal static class Program
  7      [STAThread]
  8      static void Main()
 10          CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
~~~

[STAThread] задаёт однопоточную модель COM для главного потока Windows Forms. Это важно для системных диалогов и буфера обмена. Атрибут не запрещает программе создавать другие потоки. Main — точка входа. CurrentCulture задаёт привычное русское форматирование чисел. Явная InvariantCulture при разборе имеет приоритет над текущей культурой.

### Строки 11–14

~~~text
 11          ApplicationConfiguration.Initialize();
 12          Application.Run(new Form1());
~~~

Initialize настраивает приложение до создания окна. Application.Run запускает цикл обработки сообщений. Он вызывает обработчики при действиях пользователя и завершается при закрытии главной формы.

## Самопроверка

**Сколько проверок показать на защите?**

Покажи пять основных исходов метода — ошибку длины, каждое из трёх неравенств и успех. Для проверки ввода отдельно введи букву. Это путь формы, до Heron он не дойдёт. Внутри Any также полезно отдельно проверить NaN, ноль и ошибку на последней стороне.

**Почему нельзя оставить только проверку подкоренного выражения?**

При равенстве двух сторон в сумме третьей выражение равно нулю. Корень вычислится, хотя треугольник вырожден. К тому же исчезнет объяснение, какая сторона мешает построению.

**Где поставить точки останова?**

На вызове Heron и на строке с p. Сначала введи 3, 4, 5 и зайди в метод через F11. Потом введи 3, 1, 2. До второй точки выполнение уже не дойдёт.
