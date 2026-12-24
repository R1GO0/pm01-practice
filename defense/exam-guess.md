# Угадай число · МДК 01.01 и 01.02 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[GameForm.cs](#gameformcs) · [SettingsForm.cs](#settingsformcs) · [Program.cs](#programcs) · [Самопроверка](#самопроверка)

## GameForm.cs

Файл в архиве — «GameForm.cs».

### Строки 5–9

~~~text
  5  public sealed class GameForm : Form
  7      const int Duration = 120;
  8      readonly Stopwatch clock = new();
  9      readonly System.Windows.Forms.Timer timer = new() { Interval = 200 };
~~~

sealed запрещает дальнейшее наследование. Form даёт окно, клавиатурные события и коллекцию элементов. Duration измеряется в секундах. Stopwatch отслеживает прошедшее время, а интервал Timer в миллисекундах определяет только частоту обновления.

### Строки 10–15

~~~text
 10      readonly Label remaining = new() { AutoSize = true, AccessibleName = "Осталось времени" };
 11      readonly Label feedback = new() { AutoSize = true, AccessibleName = "Подсказка" };
 12      readonly TextBox input = new() { AccessibleName = "Число от 1 до 100", MaxLength = 6 };
 13      readonly Button check = new() { Text = "Проверить", AutoSize = true };
 14      readonly Button restart = new() { Text = "Новая игра", AutoSize = true };
 15      readonly Button settings = new() { Text = "Настройки", AutoSize = true };
~~~

readonly фиксирует ссылки на элементы управления, их свойства по-прежнему меняются. MaxLength ограничивает длину ввода, но не запрещает буквы. AccessibleName даёт полю имя для средств доступности.

### Строки 16–18

~~~text
 16      int secret, attempts, scale = 1;
 17      bool finished;
~~~

secret, attempts и finished принадлежат конкретному окну. Их значения переживают отдельные нажатия. Только scale явно получает 1, остальные числовые поля первоначально нулевые.

### Строки 19–35

~~~text
 19      public GameForm()
 21          Text = "Угадай число";
 22          StartPosition = FormStartPosition.CenterScreen;
 23          AutoScaleMode = AutoScaleMode.Dpi;
 24          var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1,
 25              AutoScroll = true };
 26          Controls.Add(grid);
 27          var prompt = new Label { Text = "Какое число от 1 до 100 я загадал?", AutoSize = true };
 28          var line = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
 29          line.Controls.AddRange([input, check]);
 30          var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
 31          actions.Controls.AddRange([restart, settings]);
 32          foreach (Control control in new Control[] { remaining, prompt, line, feedback, actions })
 34              grid.Controls.Add(control);
~~~

Конструктор собирает окно. Dpi учитывает масштаб Windows. TableLayoutPanel задаёт вертикальную структуру, FlowLayoutPanel группирует элементы в строку. Controls.Add помещает объект в дерево окна, одного new недостаточно.

### Строки 36–44

~~~text
 36          check.Click += (_, _) => GuessNumber();
 37          restart.Click += (_, _) => StartRound();
 38          settings.Click += (_, _) => OpenSettings();
 39          timer.Tick += (_, _) => UpdateTime();
 40          Shown += (_, _) => StartRound();
 41          FormClosed += (_, _) => timer.Dispose();
 42          ClientSize = new Size(LogicalToDeviceUnits(520), LogicalToDeviceUnits(360));
~~~

+= подписывает обработчики один раз. `(_, _)` пропускает отправителя и параметры события. Shown начинает партию после появления окна, FormClosed освобождает таймер. Повторная подписка в StartRound приводила бы к нескольким обработкам одного клика.

### Строки 45–51

~~~text
 45      void StartRound()
 47          secret = Random.Shared.Next(1, 101);
 48          attempts = 0;
 49          finished = false;
 50          feedback.Text = "Введи целое число";
 51          input.Clear();
~~~

Next включает нижнюю границу и исключает верхнюю. Ровно 100 возможных чисел. Если перенести вызов в GuessNumber, каждая подсказка относилась бы к другому секрету. Новая игра сбрасывает счётчик и флаг завершения.

### Строки 52–59

~~~text
 52          input.Enabled = check.Enabled = true;
 53          AcceptButton = check;
 54          clock.Restart();
 55          timer.Start();
 56          UpdateTime();
 57          input.Focus();
~~~

Цепочка присваиваний включает кнопку и поле. Enter снова вызывает проверку. Restart обнуляет прошедшее время и запускает отсчёт. Start у таймера возобновляет события, а прямой вызов UpdateTime сразу рисует 02:00.

### Строки 60–63

~~~text
 60      void UpdateTime(double? elapsed = null)
 62          if (finished) return;
 63          int left = Math.Max(0, Duration - (int)(elapsed ?? clock.Elapsed.TotalSeconds));
~~~

double? допускает отсутствие значения. Оператор ?? берёт данные секундомера только при null. Тест может передать 120 без ожидания. Приведение к int отбрасывает доли секунды, Max ограничивает остаток снизу нулём.

### Строки 64–67

~~~text
 64          remaining.Text = $"Осталось {left / 60:00}:{left % 60:00}     Попыток {attempts}";
 65          if (left == 0) Finish($"Время вышло. Было загадано {secret}");
~~~

При 61 секунде остатка целочисленное деление на 60 даёт 1, остаток % даёт 1. Формат 00 превращает их в 01:01. При нуле вызывается Finish. Задержка Tick не добавляет игроку времени при следующей проверке.

### Строки 68–73

~~~text
 68      void GuessNumber()
 70          UpdateTime();
 71          if (finished) return;
 72          if (!int.TryParse(input.Text, out int number) || number < 1 || number > 100)
 73              feedback.Text = "Нужно целое число от 1 до 100";
~~~

Время проверяется и по клику на случай задержки таймера. Если раунд закончился, return не даёт перезаписать итог. TryParse возвращает bool и записывает int через out. При неудаче || уже не проверяет границы.

### Строки 74–81

~~~text
 74          else
 76              attempts++;
 77              UpdateTime();
 78              if (finished) return;
 79              if (number == secret) { Finish($"Угадал! Это {secret}"); return; }
 80              feedback.Text = number < secret ? "Больше" : "Меньше";
~~~

Попытка считается только для целого из диапазона. Повторное обновление показывает счётчик и может завершить раунд. При равенстве нужен немедленный return, иначе подсказка затрёт победу. При секрете 42 и ответе 20 надо искать больше.

### Строки 82–95

~~~text
 82          input.Focus();
 83          input.SelectAll();
 86      void Finish(string message)
 88          finished = true;
 89          clock.Stop();
 90          timer.Stop();
 91          feedback.Text = message;
 92          check.Enabled = input.Enabled = false;
 93          AcceptButton = restart;
~~~

Focus и SelectAll позволяют напечатать следующую попытку поверх старой. В Finish останавливаются оба объекта времени, флаг защищает от повторного завершения. Enter теперь запускает следующий раунд.

### Строки 96–103

~~~text
 96      void OpenSettings()
 98          using var dialog = new SettingsForm(BackColor, scale);
 99          if (dialog.ShowDialog(this) == DialogResult.OK)
100              ApplyAppearance(dialog.ChosenColor, dialog.ScaleIndex);
101          UpdateTime(); // Время идёт и в модальном окне.
~~~

using var гарантирует Dispose при выходе. Диалог получает копии цвета и номера масштаба. ShowDialog(this) ждёт решения и блокирует ввод в главное окно, но обработка сообщений Windows продолжается. Только OK переносит настройки обратно.

### Строки 104–113

~~~text
104      void ApplyAppearance(Color color, int index)
106          scale = index;
107          BackColor = color;
108          ForeColor = color.GetBrightness() < 0.52f ? Color.White : SystemColors.ControlText;
109          foreach (var button in new[] { check, restart, settings })
111              button.UseVisualStyleBackColor = true;
112              button.ForeColor = SystemColors.ControlText;
~~~

GetBrightness выбирает светлый или тёмный текст по порогу. У кнопок свой системный фон, поэтому цвет текста назначен отдельно. Индекс сохраняется для следующего открытия настроек.

### Строки 114–118

~~~text
114          Font = scale == 1 ? Control.DefaultFont : new Font(Control.DefaultFont.FontFamily, Control.DefaultFont.Size + 2 * (scale - 1));
115          ClientSize = new Size(LogicalToDeviceUnits(440 + scale * 80), LogicalToDeviceUnits(312 + scale * 48));
118      // Самопроверка настоящих обработчиков, без двухминутного ожидания.
~~~

Масштаб 2 увеличивает стандартный шрифт на 2 пункта и даёт базовый размер 600 × 408, до учёта DPI. LogicalToDeviceUnits переводит логические размеры в экранные. Повторный выбор того же пункта не увеличит окно ещё раз.

### Строки 119–131

~~~text
119      internal void Check()
121          void Require(bool ok) { if (!ok) throw new Exception("Проверка не прошла: " + feedback.Text); }
122          try
124              secret = 42;
125              foreach (var (value, hint) in new[] { ("101", "Нужно"), ("20", "Больше"), ("80", "Меньше"), ("42", "Угадал") })
127                  input.Text = value;
128                  check.PerformClick();
129                  Require(feedback.Text.StartsWith(hint));
131              Require(finished && attempts == 3 && !check.Enabled);
~~~

Локальная Require прерывает тест, если условие ложно. Фиксированный секрет 42 делает сценарий воспроизводимым. PerformClick запускает настоящий обработчик. Из четырёх вводов засчитаны три, 101 вне диапазона.

### Строки 132–144

~~~text
132              restart.PerformClick();
133              Require(!finished && attempts == 0 && secret is >= 1 and <= 100);
134              foreach (int i in new[] { 0, 2, 1, 2 })
136                  BeginInvoke(new Action(() => {
137                      var dialog = OwnedForms.OfType<SettingsForm>().Single();
138                      dialog.ScaleIndex = i;
139                      dialog.ChosenColor = Color.LightYellow;
140                      ((Button)dialog.AcceptButton!).PerformClick();
141                  }));
142                  settings.PerformClick();
143                  Require(scale == i && Math.Abs(Font.Size - (Control.DefaultFont.Size + 2 * (i - 1))) < .01 && BackColor == Color.LightYellow);
~~~

BeginInvoke ставит действие в очередь интерфейса. После открытия модального окна оно найдёт единственную SettingsForm через OfType и Single. Тест меняет свойства и нажимает кнопку подтверждения. ! подавляет предупреждение компилятора, но не проверяет null.

### Строки 145–158

~~~text
145              BeginInvoke(new Action(() => {
146                  var dialog = OwnedForms.OfType<SettingsForm>().Single();
147                  dialog.ScaleIndex = 0;
148                  ((Button)dialog.CancelButton!).PerformClick();
149              }));
150              settings.PerformClick();
151              Require(scale == 2);
152              UpdateTime(Duration);
153              Require(!check.Enabled && feedback.Text.Contains("Время вышло"));
155          catch (Exception e) { Console.Error.WriteLine(e); Environment.ExitCode = 1; }
156          finally { Close(); }
~~~

Проверка отмены убеждается, что старый масштаб сохранён. UpdateTime(Duration) моделирует истечение срока. При сбое ExitCode позволяет внешнему скрипту увидеть ошибку, finally закрывает форму и при успехе.

## SettingsForm.cs

Файл в архиве — «SettingsForm.cs».

### Строки 3–8

~~~text
  3  public sealed class SettingsForm : Form
  5      readonly ComboBox sizes = new() { DropDownStyle = ComboBoxStyle.DropDownList,
  6          AccessibleName = "Масштаб" };
  7      readonly Button swatch = new() { AutoSize = true, Text = "Выбрать цвет…" };
  8      public int ScaleIndex { get => sizes.SelectedIndex; set => sizes.SelectedIndex = value; }
~~~

DropDownList позволяет выбрать только готовый пункт. Индекс начинается с 0. Свойство ScaleIndex перенаправляет чтение и запись в SelectedIndex, поэтому не нужны две независимые копии значения.

### Строки 9–18

~~~text
  9      public Color ChosenColor
 11          get => swatch.BackColor;
 12          set
 14              swatch.BackColor = value;
 15              swatch.ForeColor = value.GetBrightness() < .52f ? Color.White : Color.Black;
~~~

У ChosenColor чтение берёт фон образца. В set неявный параметр value содержит присвоенный цвет. Одновременно меняется контраст подписи. Это пока локальный выбор окна настроек.

### Строки 19–28

~~~text
 19      public SettingsForm(Color color, int index)
 21          Text = "Настройки игры";
 22          StartPosition = FormStartPosition.CenterParent;
 23          FormBorderStyle = FormBorderStyle.FixedDialog;
 24          MaximizeBox = MinimizeBox = false;
 25          AutoSize = true;
 26          AutoSizeMode = AutoSizeMode.GrowAndShrink;
 27          var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown,
 28              AutoSize = true, WrapContents = false, AutoSizeMode = AutoSizeMode.GrowAndShrink };
~~~

CenterParent позиционирует относительно владельца. FixedDialog отключает свободное растягивание. GrowAndShrink подбирает размер под содержимое. TopDown и WrapContents управляют расположением группы.

### Строки 29–31

~~~text
 29          sizes.Items.AddRange(["Мелкий", "Средний", "Крупный"]);
 30          ScaleIndex = index;
 31          ChosenColor = color;
~~~

Сначала список заполняют, затем выбирают индекс. Попытка установить индекс 2 в ещё пустом списке привела бы к ошибке. Исходный цвет нужен, чтобы повторное открытие показывало текущие настройки.

### Строки 32–36

~~~text
 32          swatch.Click += (_, _) =>
 34              using var picker = new ColorDialog { Color = ChosenColor, FullOpen = true };
 35              if (picker.ShowDialog(this) == DialogResult.OK) ChosenColor = picker.Color;
~~~

Внутри первого диалога открывается второй, системный ColorDialog. using освобождает его после клика. Отмена выбора цвета сохраняет предыдущий образец, а отмена всей формы отменяет и другие ещё не применённые изменения.

### Строки 37–47

~~~text
 37          var ok = new Button { Text = "Применить", DialogResult = DialogResult.OK, AutoSize = true };
 38          var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, AutoSize = true };
 39          var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
 40          row.Controls.AddRange([ok, cancel]);
 41          panel.Controls.AddRange([new Label { Text = "Масштаб окна и текста", AutoSize = true }, sizes,
 42              new Label { Text = "Фон главного окна", AutoSize = true }, swatch, row]);
 43          Controls.Add(panel);
 44          AcceptButton = ok;
 45          CancelButton = cancel;
~~~

DialogResult кнопки закрывает модальное окно и становится результатом ShowDialog. AcceptButton и CancelButton дают те же действия через Enter и Escape.

## Program.cs

Файл в архиве — «Program.cs».

### Строки 5–8

~~~text
  5      [STAThread]
  6      static void Main(string[] args)
  8          ApplicationConfiguration.Initialize();
~~~

[STAThread] задаёт однопоточную модель COM для главного потока Windows Forms. Это важно для системных диалогов и буфера обмена. Атрибут не запрещает программе создавать другие потоки. Main — точка входа.

### Строки 9–13

~~~text
  9          using var form = new GameForm();
 10          if (args.Contains("--check")) form.Shown += (_, _) => form.Check();
 11          Application.Run(form);
~~~

Initialize настраивает приложение до создания окна. Application.Run запускает цикл обработки сообщений. Он вызывает обработчики при действиях пользователя и завершается при закрытии главной формы. using освобождает окно. Аргумент --check подписывает самопроверку на Shown, когда элементы уже доступны. Без аргумента идёт обычная работа.

## Самопроверка

**Можно ли уменьшать счётчик на единицу при каждом Tick?**

При интервале 200 мс он уменьшался бы примерно пять раз за секунду. Даже с интервалом 1000 мс события могут запаздывать. Поэтому измеряю время секундомером.

**Как связаны два модуля без глобальной переменной?**

Главная форма передаёт исходные значения конструктору, затем читает два открытых свойства только после подтверждения. SettingsForm не меняет GameForm напрямую.
