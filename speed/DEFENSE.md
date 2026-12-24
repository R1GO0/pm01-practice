# Перевод скорости · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[MainActivity.java](#mainactivityjava) · [main.dart](#maindart) · [widget_test.dart](#widget_testdart) · [activity_main.xml](#activity_mainxml) · [Самопроверка](#самопроверка)

## MainActivity.java

Файл в архиве — «android-java/app/src/main/java/org/pm01/speed/MainActivity.java».

### Строки 9–12

~~~text
  9  public class MainActivity extends Activity {
 10      private EditText input;
 11      private ArrayAdapter<String> adapter;
 12      private ListView list;
~~~

Activity хранит ссылки на поле, список и адаптер. `ArrayAdapter<String>` знает, как отобразить одну строку. Создать его заново внутри calculate означало бы потерять предыдущую историю.

### Строки 13–21

~~~text
 13      @Override protected void onCreate(Bundle state) {
 14          super.onCreate(state);
 15          setContentView(R.layout.activity_main);
 16          input = findViewById(R.id.value);
 17          list = findViewById(R.id.items);
 18          adapter = new ArrayAdapter<>(this, android.R.layout.simple_list_item_1);
 19          list.setAdapter(adapter);
~~~

super.onCreate выполняет базовую инициализацию. setContentView создаёт элементы из XML. Только после этого findViewById найдёт объекты по идентификаторам. simple_list_item_1 — готовая разметка для одной текстовой строки.

### Строки 22–24

~~~text
 22      public void calculate(View view) {
 23          String raw = input.getText().toString().trim().replace(',', '.');
 24          if (!raw.matches("[0-9]+(\\.[0-9]+)?")) {
~~~

getText возвращает редактируемое содержимое. toString фиксирует текущее значение, trim убирает пробелы по краям, replace унифицирует запятую и точку. matches проверяет всю строку. [0-9]+ требует цифры, группа с ? добавляет необязательную дробную часть. В строковом литерале Java обратная косая черта удваивается.

### Строки 25–27

~~~text
 25              input.setError("Введите скорость, например 2,5");
 26              return;
~~~

setError показывает причину у поля. return не даёт создать BigDecimal из пустой строки. Отрицательные значения и запись .5 здесь отклоняются. Для половины введи 0,5.

### Строки 28–29

~~~text
 28          BigDecimal v = new BigDecimal(raw);
 29          String kmh = v.multiply(new BigDecimal("3.6")).stripTrailingZeros().toPlainString();
~~~

BigDecimal строится из текста, поэтому не наследует приближение двоичного double. Один час содержит 3600 секунд, в километре 1000 метров, отсюда 3,6. Для 5 получается 18.0, stripTrailingZeros удаляет хвост, toPlainString избегает записи с экспонентой.

### Строки 30–36

~~~text
 30          adapter.add(raw + " м/с = " + kmh + " км/ч");
 31          list.setSelection(adapter.getCount() - 1);
 32          input.selectAll();
 35      public void clear(View view) { adapter.clear(); }
~~~

add дополняет адаптер и обычно сам уведомляет список. При трёх строках последний индекс 2, поэтому getCount() − 1. selectAll выделяет поле для следующего ввода. clear очищает именно адаптер.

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
 10          title: 'Перевод скорости',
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

### Строки 27–36

~~~text
 27    final input = TextEditingController();
 28    final history = <String>[];
 29    String? error;
 30    @override
 31    void dispose() {
 32      input.dispose();
 33      super.dispose();
 36  // Умножаем десятичную запись на 36 и сдвигаем разделитель ещё на один разряд.
~~~

final фиксирует ссылки на контроллер и историю, но список можно пополнять. String? позволяет отличать отсутствие ошибки от текста. Контроллер живёт дольше одного build, его освобождают в dispose до вызова родительского метода.

### Строки 37–39

~~~text
 37    String convert(String raw) {
 38      final parts = raw.split('.');
 39      final places = (parts.length == 2 ? parts.last.length : 0) + 1;
~~~

Для 0.05 после split получатся «0» и «05». Два знака в исходной дроби плюс один от множителя 3,6 дают places = 3. Для целого 5 понадобится один знак.

### Строки 40–42

~~~text
 40      final digits = (BigInt.parse(parts.join()) * BigInt.from(36))
 41          .toString()
 42          .padLeft(places + 1, '0');
~~~

join убирает точку, BigInt.parse превращает «005» в 5. Умножаем на 36, получаем 180. padLeft доводит длину до четырёх символов «0180». Иначе перед точкой не осталось бы цифры. BigInt допускает длинный ввод без переполнения обычного int.

### Строки 43–47

~~~text
 43      final cut = digits.length - places;
 44      return (digits.substring(0, cut) + '.' + digits.substring(cut))
 45          .replaceFirst(RegExp(r'\.?0+$'), '');
~~~

cut = 4 − 3 = 1. substring до границы даёт «0», с границы — «180». Получаем 0.180. Выражение в конце убирает конечные нули и ставшую лишней точку. Для 50 результат 180.0 превращается в 180, значимый ноль остаётся.

### Строки 48–53

~~~text
 48    void calculate() {
 49      final raw = input.text.trim().replaceAll(',', '.');
 50      if (!RegExp(r'^[0-9]+(\.[0-9]+)?$').hasMatch(raw)) {
 51        setState(() => error = 'Введите скорость, например 2,5');
 52        return;
~~~

trim и replaceAll подготавливают ввод. Якоря начала и конца не дают принять часть строки вроде 5abc. В сырой строке r обратная косая черта попадает прямо в регулярное выражение. Ошибка вызывает перестройку и досрочный выход.

### Строки 54–61

~~~text
 54      setState(() {
 55        error = null;
 56        history.add('$raw м/с = ' + convert(raw) + ' км/ч');
 58      input.selection =
 59          TextSelection(baseOffset: 0, extentOffset: input.text.length);
~~~

setState выполняет изменение сразу и помечает экран для перестройки. Старая ошибка снимается, в историю добавляется результат. Диапазон выделения относится к исходному тексту контроллера.

### Строки 62–75

~~~text
 62    @override
 63    Widget build(BuildContext context) => Scaffold(
 64          backgroundColor: const Color(0xfff8fafc),
 65          appBar: AppBar(
 66              title: const Text('Перевод скорости'),
 67              backgroundColor: const Color(0xfff8fafc)),
 68          body: SafeArea(
 69            child: Align(
 70                alignment: Alignment.topCenter,
 71                child: ConstrainedBox(
 72                    constraints: const BoxConstraints(maxWidth: 620),
 73                    child: Padding(
 74                        padding: const EdgeInsets.all(16),
 75                        child: Column(children: [
~~~

Scaffold даёт структуру экрана. SafeArea учитывает системные области, Align и ConstrainedBox ограничивают ширину на компьютере. Column располагает элементы сверху вниз.

### Строки 76–86

~~~text
 76                          TextField(
 77                              controller: input,
 78                              maxLength: 48,
 79                              keyboardType: const TextInputType.numberWithOptions(
 80                                  decimal: true),
 81                              decoration: InputDecoration(
 82                                  labelText: 'Скорость, м/с',
 83                                  counterText: '',
 84                                  errorText: error),
 85                              onSubmitted: (_) => calculate()),
 86                          const SizedBox(height: 12),
~~~

Цифровая клавиатура подсказывает вариант ввода, но не проверяет вставленный текст. errorText связан с состоянием. onSubmitted получает строку и игнорирует её, потому что calculate сам читает контроллер.

### Строки 87–99

~~~text
 87                          Row(children: [
 88                            Expanded(
 89                                child: FilledButton(
 90                                    onPressed: calculate,
 91                                    child: const Text('Calculate'))),
 92                            const SizedBox(width: 8),
 93                            OutlinedButton(
 94                                onPressed: () => setState(() {
 95                                      history.clear();
 96                                      error = null;
 97                                    }),
 98                                child: const Text('Clear'))
 99                          ]),
~~~

onPressed получает саму функцию без скобок. Expanded в Row делит ширину. При очистке список изменяется внутри setState, иначе ранее построенный интерфейс мог бы остаться прежним.

### Строки 100–114

~~~text
100                          const SizedBox(height: 16),
101                          Expanded(
102                              child: history.isEmpty
103                                  ? const Center(
104                                      child: Text('Здесь появятся расчёты'))
105                                  : ListView.separated(
106                                      itemCount: history.length,
107                                      separatorBuilder: (_, index) =>
108                                          const Divider(height: 1),
109                                      itemBuilder: (_, index) =>
110                                          ListTile(title: Text(history[index])))),
111                        ])))),
112          ),
~~~

Оставшаяся высота отдана истории. Выбор между пустым состоянием и списком зависит от history.isEmpty. Индекс строящейся строки используется для чтения той же позиции в истории.

## widget_test.dart

Файл в архиве — «flutter/test/widget_test.dart».

### Строки 5–10

~~~text
  5  void main() {
  6    for (final size in [const Size(360, 740), const Size(1280, 800)]) {
  7      testWidgets('Перевод скорости $size', (tester) async {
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

### Строки 17–47

~~~text
 17        Future<void> enter(String s, [int index = 0]) async {
 18          await tester.enterText(find.byType(TextField).at(index), s);
 19          await tester.pump();
 22        await enter('5');
 23        await tap('Calculate');
 24        await enter('2');
 25        await tap('Calculate');
 26        await enter('7');
 27        await tap('Calculate');
 28        for (final row in [
 29          '5 м/с = 18 км/ч',
 30          '2 м/с = 7.2 км/ч',
 31          '7 м/с = 25.2 км/ч'
 32        ]) {
 33          expect(find.text(row), findsOneWidget);
 35        await tap('Clear');
 36        await tap('Clear');
 37        expect(find.text('Здесь появятся расчёты'), findsOneWidget);
 38        await enter('0,5');
 39        await tap('Calculate');
 40        expect(find.text('0.5 м/с = 1.8 км/ч'), findsOneWidget);
 41        await enter('');
 42        await tap('Calculate');
 43        expect(find.textContaining('Введите скорость'), findsOneWidget);
 44        expect(tester.takeException(), isNull);
~~~

Вспомогательный enter выбирает поле по типу и индексу. Параметр в квадратных скобках необязателен. Проверяются три записи истории одновременно, двойная очистка, десятичная запятая и пустое поле. expect сопоставляет наблюдаемое с ожидаемым. findsOneWidget требует ровно одно совпадение, findsNothing — ни одного. Это проверка Flutter, она не запускает Android Activity.

## activity_main.xml

Файл в архиве — «android-java/app/src/main/res/layout/activity_main.xml».

### Строки 1–6

~~~text
  1  <LinearLayout xmlns:android="http://schemas.android.com/apk/res/android"
  2      android:id="@+id/page" android:orientation="vertical"
  3      android:layout_width="match_parent" android:layout_height="match_parent"
  4      android:padding="16dp" android:background="#F8FAFC">
  5      <TextView android:layout_width="match_parent" android:layout_height="wrap_content"
  6          android:padding="8dp" android:layout_marginBottom="12dp" android:background="#F8FAFC"
~~~

Разметка становится объектами только после setContentView. Запись @+id создаёт идентификатор, R.id в Java обращается к нему. match_parent занимает доступное место, wrap_content исходит из содержимого. dp задаёт размеры с учётом плотности экрана, sp учитывает пользовательский масштаб текста.

### Строки 7–14

~~~text
  7          android:text="@string/app_name" android:textSize="22sp" android:textColor="#16354B" />
  8      <ListView android:id="@+id/items" android:layout_width="match_parent" android:layout_height="0dp" android:layout_weight="1" android:choiceMode="singleChoice" />
  9      <EditText android:id="@+id/value" android:layout_width="match_parent" android:layout_height="wrap_content" android:hint="Скорость, м/с" android:inputType="numberDecimal" android:maxLength="48" android:singleLine="true" android:imeOptions="actionDone" android:minHeight="52dp" />
 10      <LinearLayout android:orientation="horizontal" android:layout_width="match_parent" android:layout_height="wrap_content">
 11          <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Calculate" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="calculate"  />
 12          <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Clear" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="clear"  />
 13      </LinearLayout>
 14  </LinearLayout>
~~~

Вертикальная разметка отдаёт ListView остаток высоты через 0dp и вес 1. У EditText ограничена длина и подсказан формат. Две кнопки делят ширину за счёт одинакового веса. Имена calculate и clear должны совпасть с публичными методами Activity.

## Самопроверка

**Останется ли история после пересоздания Activity?**

Код создаёт новый адаптер в onCreate и не восстанавливает его содержимое. Для сохранения при пересоздании можно хранить список в ViewModel или восстановить из сохранённого состояния.

**Зачем так много кода вместо умножения на 3.6?**

Для короткого учебного решения допустим double с управляемым округлением. Здесь цель — точно воспроизвести десятичную запись даже для длинной дроби. Цена такого решения — явная работа с разрядами.
