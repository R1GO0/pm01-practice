# Звёздочки и копирование · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[MainActivity.java](#mainactivityjava) · [main.dart](#maindart) · [widget_test.dart](#widget_testdart) · [activity_main.xml](#activity_mainxml) · [Самопроверка](#самопроверка)

## MainActivity.java

Файл в архиве — «android-java/app/src/main/java/org/pm01/copy/MainActivity.java».

### Строки 9–17

~~~text
  9  public class MainActivity extends Activity {
 10      private TextView first, second;
 11      @Override protected void onCreate(Bundle state) {
 12          super.onCreate(state);
 13          setContentView(R.layout.activity_main);
 14          first = findViewById(R.id.first);
 15          second = findViewById(R.id.second);
~~~

Обе ссылки нужны после завершения onCreate, поэтому они поля Activity. Сначала загружается XML, затем по двум разным id получаем конкретные TextView.

### Строка 18

~~~text
 18      public void onAdd(View view) { first.append("*"); }
~~~

append добавляет один символ к текущему тексту. setText со звёздочкой вместо append каждый раз заменял бы всё содержимое.

### Строки 19–20

~~~text
 19      public void onCopy(View view) { second.setText(first.getText()); }
~~~

getText возвращает текущее содержимое первой надписи. setText задаёт его второй. Связи для автоматического обновления здесь нет. public void и параметр View требуются для обработчика, указанного по имени в XML.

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
 10          title: 'Звёздочки и копирование',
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

### Строки 27–37

~~~text
 27    String first = 'TextView1', second = 'TextView2';
 28    Widget line(String text) => Expanded(
 29        flex: 2,
 30        child: Container(
 31            width: double.infinity,
 32            color: const Color(0xffe6eff5),
 33            padding: const EdgeInsets.all(12),
 34            margin: const EdgeInsets.only(bottom: 8),
 35            child: SingleChildScrollView(
 36                child: Text(text, style: const TextStyle(fontSize: 20)))));
 37    @override
~~~

Две строки существуют в состоянии экрана. Вспомогательный виджет line принимает текущее значение, Expanded делит доступное пространство. После изменения Flutter строит подписи заново.

### Строки 38–49

~~~text
 38    Widget build(BuildContext context) => Scaffold(
 39          backgroundColor: const Color(0xfff8fafc),
 40          appBar: AppBar(
 41              title: const Text('Звёздочки и копирование'),
 42              backgroundColor: const Color(0xfff8fafc)),
 43          body: SafeArea(
 44            child: Align(
 45                alignment: Alignment.topCenter,
 46                child: ConstrainedBox(
 47                    constraints: const BoxConstraints(maxWidth: 620),
 48                    child: Padding(
 49                        padding: const EdgeInsets.all(16),
~~~

Экран передаёт в line два разных значения. Вызов функции построения не создаёт постоянную связь между переменными.

### Строки 50–69

~~~text
 50                        child: Column(
 51                            crossAxisAlignment: CrossAxisAlignment.stretch,
 52                            children: [
 53                              line(first),
 54                              line(second),
 55                              Expanded(
 56                                  child: FilledButton(
 57                                      onPressed: () =>
 58                                          setState(() => first += '*'),
 59                                      child: const Text('Add *'))),
 60                              const SizedBox(height: 8),
 61                              Expanded(
 62                                  child: OutlinedButton(
 63                                      onPressed: () =>
 64                                          setState(() => second = first),
 65                                      child: const Text('Copy')))
 66                            ])))),
 67          ),
~~~

В обработчиках setState выполняет либо добавление символа, либо присваивание второй строке первой. Строки неизменяемы, при следующем добавлении first получает новое значение, second остаётся прежней.

## widget_test.dart

Файл в архиве — «flutter/test/widget_test.dart».

### Строки 5–10

~~~text
  5  void main() {
  6    for (final size in [const Size(360, 740), const Size(1280, 800)]) {
  7      testWidgets('Звёздочки и копирование $size', (tester) async {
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

### Строки 17–26

~~~text
 17        await tap('Add *');
 18        await tap('Add *');
 19        await tap('Copy');
 20        expect(find.text('TextView1**'), findsNWidgets(2));
 21        await tap('Add *');
 22        expect(find.text('TextView1**'), findsOneWidget);
 23        expect(tester.takeException(), isNull);
~~~

Сценарий сравнивает содержимое до и после копирования. Проверка количества одинаковых надписей различает изменение одной и обеих. expect сопоставляет наблюдаемое с ожидаемым. findsOneWidget требует ровно одно совпадение, findsNothing — ни одного. Это проверка Flutter, она не запускает Android Activity.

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

### Строки 7–12

~~~text
  7          android:text="@string/app_name" android:textSize="22sp" android:textColor="#16354B" />
  8      <TextView android:id="@+id/first" android:layout_width="match_parent" android:layout_height="0dp" android:text="TextView1" android:textSize="20sp" android:textColor="#142F40" android:padding="14dp" android:layout_marginBottom="8dp" android:background="#E6EFF5" android:layout_weight="2" />
  9      <TextView android:id="@+id/second" android:layout_width="match_parent" android:layout_height="0dp" android:text="TextView2" android:textSize="20sp" android:textColor="#142F40" android:padding="14dp" android:layout_marginBottom="8dp" android:background="#E6EFF5" android:layout_weight="2" />
 10      <Button android:layout_width="match_parent" android:layout_height="0dp" android:layout_weight="1" android:text="Add *" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:onClick="onAdd"  />
 11      <Button android:layout_width="match_parent" android:layout_height="0dp" android:layout_weight="1" android:text="Copy" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:onClick="onCopy"  />
 12  </LinearLayout>
~~~

Имена onAdd и onCopy связывают кнопки с публичными методами. Опечатка в android:onClick может проявиться только при нажатии, когда Android попытается найти метод.

## Самопроверка

**Что покажет последовательность Add, Copy, Add?**

У первой надписи две новые звёздочки, у второй одна. Ещё одно Copy синхронизирует значения.

**Что изменится при обмене левой и правой частей присваивания?**

Копирование пойдёт в другую сторону. Вместо обновления второй надписи пропадут последние изменения первой.
