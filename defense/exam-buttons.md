# Четыре кнопки · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[MainActivity.java](#mainactivityjava) · [main.dart](#maindart) · [widget_test.dart](#widget_testdart) · [activity_main.xml](#activity_mainxml) · [Самопроверка](#самопроверка)

## MainActivity.java

Файл в архиве — «android-java/app/src/main/java/org/pm01/buttons/MainActivity.java».

### Строки 9–10

~~~text
  9  public class MainActivity extends Activity implements View.OnClickListener {
~~~

implements View.OnClickListener обещает Android, что у Activity есть метод onClick(View). @Override позволяет компилятору проверить сигнатуру.

### Строки 11–16

~~~text
 11      @Override protected void onCreate(Bundle state) {
 12          super.onCreate(state);
 13          setContentView(R.layout.activity_main);
 14          for (int id : new int[]{R.id.b1, R.id.b2, R.id.b3, R.id.b4})
 15              findViewById(id).setOnClickListener(this);
~~~

После загрузки разметки цикл перебирает четыре числовых идентификатора. Для каждой найденной кнопки регистрируется один и тот же объект this. Сами кнопки остаются разными.

### Строки 17–21

~~~text
 18      @Override public void onClick(View view) {
 19          ((Button) view).setText(R.string.stars);
~~~

Android передаёт нажатый объект в view. У базового View нет setText, поэтому ссылка приводится к Button. R.string.stars — идентификатор ресурса. Если подключить такой слушатель к обычному View, приведение завершится ошибкой.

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
 10          title: 'Четыре кнопки',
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

### Строки 27–29

~~~text
 27    final labels = ['Btn1', 'Btn2', 'Btn3', 'Btn4'];
 28    void mark(int index) => setState(() => labels[index] = '***');
 29    @override
~~~

У списка четыре элемента с индексами 0–3. final запрещает заменить саму переменную, но labels[1] разрешено присвоить новую строку. setState сообщает Flutter об изменении.

### Строки 30–39

~~~text
 30    Widget build(BuildContext context) => Scaffold(
 31          backgroundColor: const Color(0xfff8fafc),
 32          appBar: AppBar(
 33              title: const Text('Четыре кнопки'),
 34              backgroundColor: const Color(0xfff8fafc)),
 35          body: SafeArea(
 36            child: Align(
 37                alignment: Alignment.topCenter,
 38                child: ConstrainedBox(
 39                    constraints: const BoxConstraints(maxWidth: 620),
~~~

build строит интерфейс из текущего списка. Последующие перестройки не возвращают исходные подписи, так как список хранится в State вне build.

### Строки 40–54

~~~text
 40                    child: Padding(
 41                        padding: const EdgeInsets.all(16),
 42                        child: ListView(children: [
 43                          for (int i = 0; i < labels.length; i++)
 44                            Padding(
 45                                padding: const EdgeInsets.only(bottom: 12),
 46                                child: SizedBox(
 47                                    height: 56,
 48                                    child: FilledButton(
 49                                        onPressed: () => mark(i),
 50                                        child: Text(labels[i]))))
 51                        ])))),
 52          ),
~~~

При построении кнопок каждая функция нажатия запоминает свой индекс. Передаётся функция, а не результат немедленного вызова mark. Второй клик по той же кнопке повторно присваивает то же значение.

## widget_test.dart

Файл в архиве — «flutter/test/widget_test.dart».

### Строки 5–10

~~~text
  5  void main() {
  6    for (final size in [const Size(360, 740), const Size(1280, 800)]) {
  7      testWidgets('Четыре кнопки $size', (tester) async {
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

### Строки 17–24

~~~text
 17        await tap('Btn2');
 18        await tap('Btn4');
 19        expect(find.text('***'), findsNWidgets(2));
 20        expect(find.text('Btn1'), findsOneWidget);
 21        expect(tester.takeException(), isNull);
~~~

Два нажатия должны дать ровно две одинаковые подписи. Проверка неизменённых кнопок выявляет ошибочное обновление всех элементов сразу. expect сопоставляет наблюдаемое с ожидаемым. findsOneWidget требует ровно одно совпадение, findsNothing — ни одного. Это проверка Flutter, она не запускает Android Activity.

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

### Строки 7–14

~~~text
  7              android:padding="8dp" android:layout_marginBottom="12dp" android:background="#F8FAFC"
  8              android:text="@string/app_name" android:textSize="22sp" android:textColor="#16354B" />
  9          <Button android:layout_width="match_parent" android:layout_height="wrap_content" android:text="@string/button1" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:id="@+id/b1"  />
 10          <Button android:layout_width="match_parent" android:layout_height="wrap_content" android:text="@string/button2" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:id="@+id/b2"  />
 11          <Button android:layout_width="match_parent" android:layout_height="wrap_content" android:text="@string/button3" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:id="@+id/b3"  />
 12          <Button android:layout_width="match_parent" android:layout_height="wrap_content" android:text="@string/button4" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:id="@+id/b4"  />
 13      </LinearLayout>
 14  </ScrollView>
~~~

Четыре id различают источники нажатий. Значения из strings.xml позволяют вынести подписи из кода. Слушатель назначается программно, поэтому искать имя onClick в XML здесь не требуется.

## Самопроверка

**Зачем здесь четыре кнопки, если обработчик один?**

Обработчик получает источник события. Нажатие второй кнопки передаст вторую, поэтому остальные сохранят подписи.

**Почему не хранить одну строку для всех кнопок?**

Они должны меняться независимо. Если все подписи читают одну переменную, нажатие изменит сразу четыре.
