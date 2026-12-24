# Цвета текста и фона · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[MainActivity.java](#mainactivityjava) · [main.dart](#maindart) · [widget_test.dart](#widget_testdart) · [activity_main.xml](#activity_mainxml) · [Самопроверка](#самопроверка)

## MainActivity.java

Файл в архиве — «android-java/app/src/main/java/org/pm01/colors/MainActivity.java».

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

В полях сохраняются ссылки на две надписи. В onCreate они привязываются к объектам уже загруженной разметки. Текущий цвет хранится в самих элементах.

### Строки 18–25

~~~text
 18      private int background(View view) {
 19          String name = view.getTag().toString();
 20          if (name.equals("yellow")) return getColor(R.color.yellow);
 21          if (name.equals("red")) return getColor(R.color.red);
 22          if (name.equals("blue")) return getColor(R.color.blue);
 23          return getColor(R.color.black);
~~~

getTag читает метку кнопки из XML. equals сравнивает содержимое строк. getColor переводит идентификатор ресурса в значение цвета. При незнакомой метке выбран чёрный, при отсутствующем tag вызов toString был бы ошибкой.

### Строки 26–32

~~~text
 26      public void paintText(View view) {
 27          for (TextView label : new TextView[]{first, second}) {
 28              label.setBackgroundColor(background(view));
 29              label.setTextColor(((Button) view).getCurrentTextColor());
~~~

Цикл обрабатывает две надписи одинаково. Фон берётся из метки, цвет букв из нажатой кнопки. Приведение к Button необходимо для доступа к getCurrentTextColor у текстового элемента.

### Строки 33–36

~~~text
 33      public void paintPage(View view) {
 34          findViewById(R.id.page).setBackgroundColor(background(view));
~~~

Здесь идентификатор page относится к корневому контейнеру. Установка его фона не переписывает собственные фоны двух надписей.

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
 10          title: 'Цвета текста и фона',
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

### Строки 27–30

~~~text
 27    Color pageColor = const Color(0xfff8fafc),
 28        background = const Color(0xffe6eff5),
 29        ink = Colors.black;
 30    static const red = Color(0xffb00000), blue = Color(0xff154596);
~~~

У страницы и надписей разные фоны. ink задаёт цвет букв. В 0xffRRGGBB первые две цифры ff означают полную непрозрачность. static const хранит неизменяемые общие цвета.

### Строки 31–38

~~~text
 31    Widget paint(String name, Color bg, Color fg, {bool page = false}) => Padding(
 32        padding: const EdgeInsets.all(4),
 33        child: FilledButton(
 34            style: FilledButton.styleFrom(
 35                backgroundColor: bg,
 36                foregroundColor: fg,
 37                minimumSize: const Size(0, 52),
 38                padding: const EdgeInsets.symmetric(horizontal: 8)),
~~~

Функция paint создаёт однотипные кнопки. Именованный параметр page по умолчанию false. Пара bg и fg задаёт образец на самой кнопке.

### Строки 39–48

~~~text
 39            onPressed: () => setState(() {
 40                  if (page) {
 41                    pageColor = bg;
 42                  } else {
 43                    background = bg;
 44                    ink = fg;
 46                }),
 47            child: Text(name)));
 48    @override
~~~

Замыкание сохраняет переданные цвета и флаг. В одной ветке меняется только pageColor, в другой одновременно меняются background и ink. Одна перестройка показывает согласованную пару.

### Строки 49–87

~~~text
 49    Widget build(BuildContext context) => Scaffold(
 50          backgroundColor: pageColor,
 51          appBar: AppBar(
 52              title: const Text('Цвета текста и фона'),
 53              backgroundColor: const Color(0xfff8fafc)),
 54          body: SafeArea(
 55            child: Align(
 56                alignment: Alignment.topCenter,
 57                child: ConstrainedBox(
 58                    constraints: const BoxConstraints(maxWidth: 620),
 59                    child: Padding(
 60                        padding: const EdgeInsets.all(16),
 61                        child: ListView(children: [
 62                          for (final s in ['TextView1', 'TextView2'])
 63                            Container(
 64                                key: ValueKey(s),
 65                                color: background,
 66                                padding: const EdgeInsets.all(16),
 67                                margin: const EdgeInsets.all(4),
 68                                child: Text(s,
 69                                    style: TextStyle(color: ink, fontSize: 20))),
 70                          paint('Red - Green', red, const Color(0xff87ff88)),
 71                          paint('Yellow - Blue', Colors.yellow, blue),
 72                          paint('Black - White', Colors.black, Colors.white),
 73                          Row(children: [
 74                            Expanded(
 75                                child:
 76                                    paint('Red', red, Colors.white, page: true)),
 77                            Expanded(
 78                                child: paint('Blue', blue, Colors.white,
 79                                    page: true)),
 80                            Expanded(
 81                                child: paint('Black', Colors.black, Colors.white,
 82                                    page: true))
 83                          ])
 84                        ])))),
 85          ),
~~~

build заново читает цвета для страницы и надписей. Вызовы paint с page: true направляют действие на страницу. Остальные используют значение по умолчанию.

## widget_test.dart

Файл в архиве — «flutter/test/widget_test.dart».

### Строки 5–10

~~~text
  5  void main() {
  6    for (final size in [const Size(360, 740), const Size(1280, 800)]) {
  7      testWidgets('Цвета текста и фона $size', (tester) async {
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

### Строки 17–30

~~~text
 17        await tap('Yellow - Blue');
 18        await tap('Blue');
 19        for (final s in ['TextView1', 'TextView2']) {
 20          expect(tester.widget<Container>(find.byKey(ValueKey(s))).color,
 21              Colors.yellow);
 22          expect(tester.widget<Text>(find.text(s)).style!.color,
 23              const Color(0xff154596));
 25        expect(tester.widget<Scaffold>(find.byType(Scaffold)).backgroundColor,
 26            const Color(0xff154596));
 27        expect(tester.takeException(), isNull);
~~~

Проверяется внешний вид после нажатий. Одного наличия текста недостаточно для проверки изменения цвета, важны свойства виджетов. expect сопоставляет наблюдаемое с ожидаемым. findsOneWidget требует ровно одно совпадение, findsNothing — ни одного. Это проверка Flutter, она не запускает Android Activity.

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

### Строки 7–20

~~~text
  7              android:padding="8dp" android:layout_marginBottom="12dp" android:background="#F8FAFC"
  8              android:text="@string/app_name" android:textSize="22sp" android:textColor="#16354B" />
  9          <TextView android:id="@+id/first" android:layout_width="match_parent" android:layout_height="wrap_content" android:text="TextView1" android:textSize="20sp" android:textColor="#142F40" android:padding="14dp" android:layout_marginBottom="8dp" android:background="#E6EFF5" />
 10          <TextView android:id="@+id/second" android:layout_width="match_parent" android:layout_height="wrap_content" android:text="TextView2" android:textSize="20sp" android:textColor="#142F40" android:padding="14dp" android:layout_marginBottom="8dp" android:background="#E6EFF5" />
 11          <Button android:layout_width="match_parent" android:layout_height="wrap_content" android:text="Red - Green" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:onClick="paintText" android:layout_margin="3dp" android:tag="red" android:textColor="@color/green" android:background="@color/red" />
 12          <Button android:layout_width="match_parent" android:layout_height="wrap_content" android:text="Yellow - Blue" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:onClick="paintText" android:layout_margin="3dp" android:tag="yellow" android:textColor="@color/blue" android:background="@color/yellow" />
 13          <Button android:layout_width="match_parent" android:layout_height="wrap_content" android:text="Black - White" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:onClick="paintText" android:layout_margin="3dp" android:tag="black" android:textColor="@color/white" android:background="@color/black" />
 14          <LinearLayout android:orientation="horizontal" android:layout_width="match_parent" android:layout_height="wrap_content">
 15              <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Red" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="paintPage" android:layout_margin="3dp" android:tag="red" android:textColor="@color/white" android:background="@color/red" />
 16              <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Blue" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="paintPage" android:layout_margin="3dp" android:tag="blue" android:textColor="@color/white" android:background="@color/blue" />
 17              <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Black" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:onClick="paintPage" android:layout_margin="3dp" android:tag="black" android:textColor="@color/white" android:background="@color/black" />
 18          </LinearLayout>
 19      </LinearLayout>
 20  </ScrollView>
~~~

Метка tag передаёт выбор цвета в Java независимо от видимой подписи. Имя обработчика определяет, будет изменена страница или пара надписей.

## Самопроверка

**Почему нельзя передать R.color.red прямо в setBackgroundColor?**

Это номер ресурса. Метод ожидает само значение цвета, которое сначала получаем через getColor.

**Как проверить независимость двух настроек?**

Сначала измени цвета надписей, затем фон страницы. У надписей должна остаться ранее выбранная пара цветов.
