# Калькулятор · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[MainActivity.java](#mainactivityjava) · [main.dart](#maindart) · [widget_test.dart](#widget_testdart) · [activity_main.xml](#activity_mainxml) · [Самопроверка](#самопроверка)

## MainActivity.java

Файл в архиве — «android-java/app/src/main/java/org/pm01/calc/MainActivity.java».

### Строки 9–19

~~~text
  9  public class MainActivity extends Activity {
 10      private EditText a, b;
 11      private TextView result;
 12      @Override protected void onCreate(Bundle state) {
 13          super.onCreate(state);
 14          setContentView(R.layout.activity_main);
 15          a = findViewById(R.id.a);
 16          b = findViewById(R.id.b);
 17          result = findViewById(R.id.result);
~~~

Поля EditText хранят текст, даже когда клавиатура цифровая. В onCreate сначала загружается макет, затем связываются оба операнда и место результата.

### Строки 20–24

~~~text
 20      public void calculate(View view) {
 21          String op = ((Button) view).getText().toString();
 22          try {
 23              long x = Long.parseLong(a.getText().toString().trim());
 24              long y = Long.parseLong(b.getText().toString().trim());
~~~

Один обработчик различает операции по тексту нажатой кнопки. Long.parseLong требует целого числа. trim разрешает пробелы по краям. Если текст кнопки поменять, надо проверить и switch.

### Строки 25–27

~~~text
 25              if (x < -1000000 || x > 1000000 || y < -1000000 || y > 1000000)
 26                  throw new NumberFormatException();
 27              android.util.Log.d("PM01", "Операция " + op);
~~~

Проверка диапазона исключает слишком большие значения. Максимальное произведение 10¹² не помещается в int, но помещается в long. Явный throw приводит к тому же сообщению, что и ошибка разбора.

### Строки 28–32

~~~text
 28              String value;
 29              switch (op) {
 30                  case "+": value = Long.toString(x + y); break;
 31                  case "-": value = Long.toString(x - y); break;
 32                  case "*": value = Long.toString(x * y); break;
~~~

Log.d помогает увидеть выбранную операцию в Logcat. break выходит из switch, чтобы следующая операция не переписала ответ. Ветка default предполагает, что четвёртая кнопка означает деление.

### Строки 33–37

~~~text
 33                  default:
 34                      if (y == 0) { result.setText("Делить на ноль нельзя"); return; }
 35                      value = BigDecimal.valueOf(x).divide(BigDecimal.valueOf(y), 8,
 36                              java.math.RoundingMode.HALF_UP).stripTrailingZeros().toPlainString();
~~~

Нулевой делитель проверяется до вычисления. BigDecimal допускает дробный результат. Для 1/3 бесконечная десятичная запись ограничена восемью знаками, HALF_UP округляет половину от нуля. Конечные лишние нули удаляются.

### Строки 38–43

~~~text
 38              result.setText(x + " " + op + " " + y + " = " + value);
 39          } catch (NumberFormatException e) {
 40              result.setText("Введите целые числа от −1 000 000 до 1 000 000");
~~~

Исключение NumberFormatException объединяет неверный текст, переполнение при чтении и ручную проверку диапазона. После сообщения обработчик заканчивается, окно остаётся доступным.

## main.dart

Файл в архиве — «flutter/lib/main.dart».

### Строки 3–7

~~~text
  3  void main() => runApp(const Practice());
  5  class Practice extends StatelessWidget {
  6    const Practice({super.key});
  7    @override
~~~

runApp помещает Practice в дерево виджетов. const означает, что конфигурацию можно создать как константу. super.key передаёт ключ родителю. Ключ помогает Flutter сопоставлять виджеты при обновлении. Корневой StatelessWidget сам не хранит изменяемое состояние.

### Строки 8–19

~~~text
  8    Widget build(BuildContext context) => MaterialApp(
  9          debugShowCheckedModeBanner: false,
 10          title: 'Калькулятор',
 11          theme: ThemeData(
 12              useMaterial3: true,
 13              colorSchemeSeed: const Color(0xff12577b),
 14              inputDecorationTheme:
 15                  const InputDecorationTheme(border: OutlineInputBorder())),
 16          home: const Exercise(),
~~~

build описывает, как выглядит интерфейс по текущим данным. BuildContext обозначает место в дереве. MaterialApp предоставляет тему и навигацию. home выбирает первый экран. Значение цвета 0xff в начале означает полную непрозрачность.

### Строки 20–26

~~~text
 20  class Exercise extends StatefulWidget {
 21    const Exercise({super.key});
 22    @override
 23    State<Exercise> createState() => _ExerciseState();
 26  class _ExerciseState extends State<Exercise> {
~~~

StatefulWidget остаётся неизменяемой конфигурацией. createState создаёт объект, где переживают перестройки данные экрана. `State<Exercise>` связывает его именно с Exercise. Подчёркивание делает имя закрытым в пределах библиотеки. @override сообщает, что переопределяется метод базового класса.

### Строки 27–35

~~~text
 27    final a = TextEditingController(), b = TextEditingController();
 28    String result = 'Результат';
 29    @override
 30    void dispose() {
 31      a.dispose();
 32      b.dispose();
 33      super.dispose();
~~~

Для каждого поля создан отдельный контроллер. Если разделить один на два поля, ввод в одно будет отражаться во втором. dispose освобождает оба.

### Строки 36–48

~~~text
 36    void calculate(String op) {
 37      final x = int.tryParse(a.text.trim(), radix: 10),
 38          y = int.tryParse(b.text.trim(), radix: 10);
 39      setState(() {
 40        if (x == null ||
 41            y == null ||
 42            x < -1000000 ||
 43            x > 1000000 ||
 44            y < -1000000 ||
 45            y > 1000000) {
 46          result = 'Введите целые числа от −1 000 000 до 1 000 000';
 47          return;
~~~

tryParse возвращает null при неудаче. radix: 10 явно задаёт десятичную систему. После проверки null и границ с досрочным выходом Dart знает, что дальше оба операнда целые.

### Строки 49–63

~~~text
 49        if (op == '/' && y == 0) {
 50          result = 'Делить на ноль нельзя';
 51          return;
 53        final String value;
 54        switch (op) {
 55          case '+':
 56            value = (x + y).toString();
 57            break;
 58          case '-':
 59            value = (x - y).toString();
 60            break;
 61          case '*':
 62            value = (x * y).toString();
 63            break;
~~~

Нулём можно умножать, поэтому проверка связана именно с делением. final String value присваивается в выбранной ветви. Для трёх целочисленных операций точность не теряется.

### Строки 64–65

~~~text
 64          default:
 65            final rounded = (x.abs() * 100000000 + y.abs() ~/ 2) ~/ y.abs();
~~~

~/ даёт целую часть частного. Для 2/3 масштабируем числитель до 200000000, прибавляем 3 ~/ 2 = 1 и делим на 3. Получаем 66666667. Добавка половины делителя обеспечивает округление до ближайшего разряда.

### Строки 66–77

~~~text
 66            final digits = rounded.toString().padLeft(9, '0');
 67            final cut = digits.length - 8;
 68            value = ((x * y < 0 ? '-' : '') +
 69                    digits.substring(0, cut) +
 70                    '.' +
 71                    digits.substring(cut))
 72                .replaceFirst(RegExp(r'\.?0+$'), '');
 74        result = '$x $op $y = $value';
~~~

padLeft гарантирует минимум одну цифру до точки и восемь после. Знак отрицателен, когда произведение операндов отрицательно. Хвостовые нули удаляются уже после вставки точки.

### Строки 78–83

~~~text
 78    Widget field(TextEditingController c, String label) => TextField(
 79        controller: c,
 80        keyboardType: const TextInputType.numberWithOptions(signed: true),
 81        decoration: InputDecoration(labelText: label),
 82        onChanged: (_) => setState(() => result = 'Результат'));
 83    @override
~~~

Вспомогательная функция строит два одинаковых поля с разными контроллерами. Цифровая клавиатура не заменяет проверку при расчёте.

### Строки 84–121

~~~text
 84    Widget build(BuildContext context) => Scaffold(
 85          backgroundColor: const Color(0xfff8fafc),
 86          appBar: AppBar(
 87              title: const Text('Калькулятор'),
 88              backgroundColor: const Color(0xfff8fafc)),
 89          body: SafeArea(
 90            child: Align(
 91                alignment: Alignment.topCenter,
 92                child: ConstrainedBox(
 93                    constraints: const BoxConstraints(maxWidth: 620),
 94                    child: Padding(
 95                        padding: const EdgeInsets.all(16),
 96                        child: ListView(children: [
 97                          field(a, 'Первое число'),
 98                          const SizedBox(height: 16),
 99                          field(b, 'Второе число'),
100                          const SizedBox(height: 16),
101                          for (final pair in ['+-', '*/'])
102                            Row(children: [
103                              for (final op in pair.split(''))
104                                Expanded(
105                                    child: Padding(
106                                        padding: const EdgeInsets.all(4),
107                                        child: FilledButton(
108                                            onPressed: () => calculate(op),
109                                            child: Text(op,
110                                                style: const TextStyle(
111                                                    fontSize: 24)))))
112                            ]),
113                          const SizedBox(height: 16),
114                          Semantics(
115                              liveRegion: true,
116                              child: Text(result,
117                                  style: Theme.of(context).textTheme.titleLarge))
118                        ])))),
119          ),
~~~

Экран читает result из State. Обработчик передаёт выбранный знак в calculate только при нажатии, поэтому перестройка сама не запускает вычисления.

## widget_test.dart

Файл в архиве — «flutter/test/widget_test.dart».

### Строки 5–10

~~~text
  5  void main() {
  6    for (final size in [const Size(360, 740), const Size(1280, 800)]) {
  7      testWidgets('Калькулятор $size', (tester) async {
  8        tester.view.devicePixelRatio = 1;
  9        tester.view.physicalSize = size;
 10        addTearDown(tester.view.reset);
~~~

Цикл регистрирует отдельный сценарий для каждого размера. async разрешает await, поэтому кадры и действия дожидаются завершения. При devicePixelRatio = 1 один логический пиксель равен одному физическому. addTearDown возвращает состояние тестового окна после проверки.

### Строки 11–16

~~~text
 11        await tester.pumpWidget(const Practice());
 12        Future<void> tap(String s) async {
 13          await tester.tap(find.text(s));
 14          await tester.pumpAndSettle();
~~~

pumpWidget устанавливает приложение. Функция tap ищет элемент по тексту, имитирует нажатие и ждёт завершения запланированных кадров. Без ожидания можно проверить прежний экран. Поиск по тексту требует, чтобы цель была однозначной.

### Строки 17–37

~~~text
 17        Future<void> enter(String s, [int index = 0]) async {
 18          await tester.enterText(find.byType(TextField).at(index), s);
 19          await tester.pump();
 22        await enter('4');
 23        await enter('7', 1);
 24        await tap('*');
 25        expect(find.text('4 * 7 = 28'), findsOneWidget);
 26        await tap('-');
 27        expect(find.text('4 - 7 = -3'), findsOneWidget);
 28        await enter('0', 1);
 29        await tap('/');
 30        expect(find.text('Делить на ноль нельзя'), findsOneWidget);
 31        await enter('8', 1);
 32        await tap('/');
 33        expect(find.text('4 / 8 = 0.5'), findsOneWidget);
 34        expect(tester.takeException(), isNull);
~~~

Индекс позволяет заполнить каждый из двух TextField отдельно. Проверка результата через текст одновременно проверяет выбор операции и отображение ответа. expect сопоставляет наблюдаемое с ожидаемым. findsOneWidget требует ровно одно совпадение, findsNothing — ни одного. Это проверка Flutter, она не запускает Android Activity.

## activity_main.xml

Файл в архиве — «android-java/app/src/main/res/layout/activity_main.xml».

### Строки 1–6

~~~text
  1  <ScrollView xmlns:android="http://schemas.android.com/apk/res/android" android:layout_width="match_parent" android:layout_height="match_parent" android:fillViewport="true">
  2      <LinearLayout xmlns:android="http://schemas.android.com/apk/res/android"
  3          android:id="@+id/page" android:orientation="vertical"
  4          android:layout_width="match_parent" android:layout_height="match_parent"
  5          android:padding="16dp" android:background="#F8FAFC">
  6          <TextView android:layout_width="match_parent" android:layout_height="wrap_content"
~~~

Разметка становится объектами только после setContentView. Запись @+id создаёт идентификатор, R.id в Java обращается к нему. match_parent занимает доступное место, wrap_content исходит из содержимого. dp задаёт размеры с учётом плотности экрана, sp учитывает пользовательский масштаб текста.

### Строки 7–21

~~~text
  7              android:padding="8dp" android:layout_marginBottom="12dp" android:background="#F8FAFC"
  8              android:text="@string/app_name" android:textSize="22sp" android:textColor="#16354B" />
  9          <EditText android:id="@+id/a" android:layout_width="match_parent" android:layout_height="wrap_content" android:hint="Первое число" android:inputType="numberSigned" android:maxLength="48" android:singleLine="true" android:imeOptions="actionDone" android:minHeight="52dp" />
 10          <EditText android:id="@+id/b" android:layout_width="match_parent" android:layout_height="wrap_content" android:hint="Второе число" android:inputType="numberSigned" android:maxLength="48" android:singleLine="true" android:imeOptions="actionDone" android:minHeight="52dp" />
 11          <LinearLayout android:orientation="horizontal" android:layout_width="match_parent" android:layout_height="wrap_content">
 12              <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="+" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="calculate"  />
 13              <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="-" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="calculate"  />
 14          </LinearLayout>
 15          <LinearLayout android:orientation="horizontal" android:layout_width="match_parent" android:layout_height="wrap_content">
 16              <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="*" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="calculate"  />
 17              <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="/" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="calculate"  />
 18          </LinearLayout>
 19          <TextView android:id="@+id/result" android:layout_width="match_parent" android:layout_height="wrap_content" android:text="Результат" android:textSize="20sp" android:textColor="#142F40" android:padding="14dp" android:layout_marginBottom="8dp" android:background="#E6EFF5" />
 20      </LinearLayout>
 21  </ScrollView>
~~~

Оба поля имеют отдельные id. Кнопки вызывают один метод. Знаки операций на кнопках одновременно служат данными для switch, поэтому произвольная замена символа умножения изменит поведение.

## Самопроверка

**Почему не написать просто x / y?**

В Java у двух long это целочисленное деление. Для 1 и 2 получилось бы 0 вместо 0,5.

**Чем отличаются / и ~/ в Dart?**

Первый оператор даёт дробный результат, второй отбрасывает дробную часть. Здесь целочисленное деление применяется после масштабирования и добавки для округления.
