# 33–34 · Делегат и два наблюдателя · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[Observers.cs](#observerscs) · [Program.cs](#programcs) · [Самопроверка](#самопроверка)

## Observers.cs

Файл в архиве — «Observers.cs».

### Строки 2–5

~~~text
  2  public delegate void Notice(object source);
  4  public class Form1 : Form
~~~

Делегат задаёт форму обработчика — один object и отсутствие результата. Событие ограничивает внешний код подпиской и отпиской. Вызывать его может сам источник. ? допускает отсутствие слушателей.

### Строки 6–17

~~~text
  6      public int Count { get; private set; }
  7      public event Notice? Changed;
  8      readonly Button send = new() { Dock = DockStyle.Fill, Text = "Сообщить" };
  9      readonly Form2 first = new();
 10      readonly Form3 second = new();
 12      public Form1()
 14          Text = "Источник";
 15          StartPosition = FormStartPosition.CenterScreen;
 16          ClientSize = new Size(280, 100);
 17          Controls.Add(send);
~~~

private set разрешает наблюдателям читать Count, изменять его может источник. Две формы создаются как поля, поэтому при следующем клике используются те же экземпляры.

### Строки 18–21

~~~text
 18          Changed += first.See;
 19          Changed += second.Do;
 20          first.FormClosed += (_, _) => Changed -= first.See;
 21          second.FormClosed += (_, _) => Changed -= second.Do;
~~~

Передаются методы без скобок. Каждое += добавляет обработчик. При закрытии конкретной формы -= удаляет именно её метод. Иначе ссылка в подписке удерживала бы закрытый объект.

### Строки 22–28

~~~text
 22          Shown += (_, _) =>
 24              first.Location = new Point(Left, Bottom + 8);
 25              second.Location = new Point(Left, Top - second.Height - 8);
 26              first.Show(this);
 27              second.Show(this);
~~~

Shown срабатывает после появления источника, когда понятны координаты. Show(this) задаёт владельца и оставляет доступной главную кнопку. ShowDialog заблокировал бы взаимодействие с ней.

### Строки 29–38

~~~text
 29          send.Click += (_, _) =>
 31              Count++;
 32              send.Text = $"Сообщить ещё раз   ·   {Count}";
 33              Changed?.Invoke(this);
~~~

Сначала увеличивается Count, затем ?.Invoke(this) синхронно передаёт источник подписчикам. Если оба окна закрыты, событие пусто и вызов пропускается. Счётчик продолжает расти.

### Строки 39–63

~~~text
 39  public class Form2 : Form
 41      public Label Output = new() { Text = "Жду события", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
 42      public Form2()
 44          Text = "Наблюдатель 1";
 45          StartPosition = FormStartPosition.Manual;
 46          ClientSize = new Size(280, 84);
 47          Controls.Add(Output);
 49      public void See(object source) => Output.Text = $"Вижу событие № {((Form1)source).Count}";
 52  public class Form3 : Form
 54      public Label Output = new() { Text = "Пока нет сообщений", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
 55      public Form3()
 57          Text = "Наблюдатель 2";
 58          StartPosition = FormStartPosition.Manual;
 59          ClientSize = new Size(280, 84);
 60          Controls.Add(Output);
 62      public void Do(object source) => Output.Text = $"Получено сообщений: {((Form1)source).Count}";
~~~

Каждая форма держит свою надпись. В See и Do приведение (Form1) даёт доступ к Count, которого нет у object. Если передать источник другого типа, возникнет InvalidCastException. Типизированный параметр Form1 позволил бы убрать приведение.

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

## Самопроверка

**Как доказать независимость подписчиков?**

Нажми один раз, закрой второе окно и нажми снова. Оставшееся должно показать 2. После закрытия обоих следующий клик должен изменить счётчик без исключения.
