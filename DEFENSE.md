# Редактор списка · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[MainActivity.java](#mainactivityjava) · [main.dart](#maindart) · [widget_test.dart](#widget_testdart) · [activity_main.xml](#activity_mainxml) · [Самопроверка](#самопроверка)

## MainActivity.java

Файл в архиве — «android-java/app/src/main/java/org/pm01/list/MainActivity.java».

### Строки 9–14

~~~text
  9  public class MainActivity extends Activity {
 10      private EditText input;
 11      private ArrayAdapter<String> adapter;
 12      private ListView list;
 13      private final java.util.List<String> values = new java.util.ArrayList<>();
 14      private int selected = -1;
~~~

values хранит данные, adapter связывает их с разметкой строки, list показывает строки. selected = −1 означает отсутствие выбора. Ноль для этого не годится, это первая позиция.

### Строки 15–31

~~~text
 15      @Override protected void onCreate(Bundle state) {
 16          super.onCreate(state);
 17          setContentView(R.layout.activity_main);
 18          input = findViewById(R.id.value);
 19          list = findViewById(R.id.items);
 20          values.add("first");
 21          values.add("second");
 22          adapter = new ArrayAdapter<>(this, R.layout.item, values);
 23          list.setAdapter(adapter);
 24          select(-1);
 25          list.setOnItemClickListener(new AdapterView.OnItemClickListener() {
 26              @Override public void onItemClick(AdapterView<?> parent, View view, int position, long id) {
 27                  select(position);
~~~

В конструктор адаптера передаётся существующий список. Сразу выключаем редактирование через select(−1). Слушатель получает position от ListView, поэтому не нужен поиск по совпадению текста.

### Строки 32–37

~~~text
 32      private void select(int position) {
 33          selected = position;
 34          boolean active = selected >= 0;
 35          findViewById(R.id.edit).setEnabled(active);
 36          findViewById(R.id.delete).setEnabled(active);
 37          input.setText(active ? values.get(selected) : "");
~~~

Флаг active включает и выключает действия. Тернарное выражение читает values.get только при активном выборе. При −1 доступ по индексу вызвал бы исключение.

### Строки 38–43

~~~text
 38          if (active) list.setItemChecked(position, true);
 39          else list.clearChoices();
 40          list.requestLayout();
 41          adapter.notifyDataSetChanged();
~~~

setItemChecked меняет выделение, clearChoices сбрасывает его. requestLayout запрашивает переразметку. После прямого изменения values нужен notifyDataSetChanged, потому что адаптер не вызывал собственный add.

### Строки 44–49

~~~text
 44      private String read() {
 45          String s = input.getText().toString().trim();
 46          if (s.isEmpty()) input.setError("Введите строку");
 47          return s;
~~~

trim отбрасывает крайние пробелы. setError показывает проблему, но сам не останавливает вызывающий метод. Для этого в add и edit есть собственный return.

### Строки 50–57

~~~text
 50      public void add(View view) {
 51          String s = read();
 52          if (s.isEmpty()) return;
 53          values.add(s);
 54          select(-1);
 55          list.setSelection(values.size() - 1);
~~~

Новая строка добавляется в конец. Сброс выбора очищает поле. setSelection прокручивает к последней позиции, её номер на единицу меньше размера.

### Строки 58–65

~~~text
 58      public void edit(View view) {
 59          if (selected < 0) return;
 60          String s = read();
 61          if (s.isEmpty()) return;
 62          values.set(selected, s);
 63          select(selected);
~~~

set заменяет выбранный элемент без изменения длины. Повторный select обновляет поле и представление. При отсутствии выбора обработчик сразу завершается.

### Строки 66–76

~~~text
 66      public void delete(View view) {
 67          if (selected >= 0) values.remove(selected);
 68          select(-1);
 71      public void clear(View view) {
 72          values.clear();
 73          select(-1);
~~~

remove с аргументом int удаляет по позиции. Следующие индексы сдвигаются, поэтому старый выбор сбрасывается. clear удаляет все элементы, сохраняя объект списка, на который ссылается адаптер.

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
 10          title: 'Редактор списка',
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
 28    final values = ['first', 'second'];
 29    int selected = -1;
 30    String? error;
 31    @override
 32    void dispose() {
 33      input.dispose();
 34      super.dispose();
~~~

Индекс и список хранятся между перестройками. String? обозначает, что ошибки может не быть. Контроллер освобождается, когда экран окончательно удаляют.

### Строки 37–42

~~~text
 37    void select(int index) {
 38      selected = index;
 39      error = null;
 40      input.text = index < 0 ? '' : values[index];
~~~

select одновременно меняет индекс, сообщение и поле. Тернарное выражение не обращается к values[−1]. Внутри нет собственного setState, потому что вызывающий код уже меняет состояние в его рамках.

### Строки 43–49

~~~text
 43    void update(String action) {
 44      setState(() {
 45        final s = input.text.trim();
 46        if ((action == 'Add' || action == 'Edit') && s.isEmpty) {
 47          error = 'Введите строку';
 48          return;
~~~

Проверка пустой строки относится только к Add и Edit. При Del и Clear текст не нужен. return внутри функции setState завершает эту функцию и позволяет показать ошибку.

### Строки 50–71

~~~text
 50        switch (action) {
 51          case 'Add':
 52            values.add(s);
 53            select(-1);
 54            break;
 55          case 'Edit':
 56            values[selected] = s;
 57            select(selected);
 58            break;
 59          case 'Del':
 60            values.removeAt(selected);
 61            select(-1);
 62            break;
 63          case 'Clear':
 64            values.clear();
 65            select(-1);
 66            break;
 71    @override
~~~

Add увеличивает длину и снимает выбор. Edit заменяет элемент на прежней позиции и сохраняет выделение. При Del элементы сдвигаются. Clear оставляет существующий объект списка пустым.

### Строки 72–97

~~~text
 72    Widget build(BuildContext context) => Scaffold(
 73          backgroundColor: const Color(0xfff8fafc),
 74          appBar: AppBar(
 75              title: const Text('Редактор списка'),
 76              backgroundColor: const Color(0xfff8fafc)),
 77          body: SafeArea(
 78            child: Align(
 79                alignment: Alignment.topCenter,
 80                child: ConstrainedBox(
 81                    constraints: const BoxConstraints(maxWidth: 620),
 82                    child: Padding(
 83                        padding: const EdgeInsets.all(16),
 84                        child: Column(children: [
 85                          Expanded(
 86                              child: values.isEmpty
 87                                  ? const Center(child: Text('Список пуст'))
 88                                  : ListView.builder(
 89                                      itemCount: values.length,
 90                                      itemBuilder: (_, i) => ListTile(
 91                                          title: Text(values[i]),
 92                                          selected: selected == i,
 93                                          selectedTileColor:
 94                                              const Color(0xffd0eafb),
 95                                          onTap: () =>
 96                                              setState(() => select(i))))),
 97                          const SizedBox(height: 12),
~~~

Список использует текущие индексы. Сравнение selected == i вычисляет подсветку каждой строки. onTap запоминает i и запускает select внутри setState.

### Строки 98–120

~~~text
 98                          TextField(
 99                              controller: input,
100                              decoration: InputDecoration(
101                                  labelText: 'Строка', errorText: error)),
102                          const SizedBox(height: 12),
103                          Row(children: [
104                            for (final action in ['Add', 'Edit', 'Del', 'Clear'])
105                              Expanded(
106                                  child: TextButton(
107                                      style: TextButton.styleFrom(
108                                          padding: const EdgeInsets.symmetric(
109                                              horizontal: 4)),
110                                      onPressed: selected < 0 &&
111                                              (action == 'Del' ||
112                                                  action == 'Edit')
113                                          ? null
114                                          : () => update(action),
115                                      child: Text(action)))
116                          ])
117                        ])))),
118          ),
~~~

Контроллер связывает поле с выбором. Цикл строит четыре кнопки. Присваивание null в onPressed отключает Del и Edit при −1. В самом update повторной защиты индекса нет, поэтому прямой вызов без выбора опасен.

## widget_test.dart

Файл в архиве — «flutter/test/widget_test.dart».

### Строки 5–10

~~~text
  5  void main() {
  6    for (final size in [const Size(360, 740), const Size(1280, 800)]) {
  7      testWidgets('Редактор списка $size', (tester) async {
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

### Строки 17–41

~~~text
 17        Future<void> enter(String s, [int index = 0]) async {
 18          await tester.enterText(find.byType(TextField).at(index), s);
 19          await tester.pump();
 22        expect(
 23            tester
 24                .widget<TextButton>(find.widgetWithText(TextButton, 'Edit'))
 25                .onPressed,
 26            isNull);
 27        await enter('first');
 28        await tap('Add');
 29        await tester.tap(find.text('first').last);
 30        await tester.pumpAndSettle();
 31        await enter('third');
 32        await tap('Edit');
 33        expect(find.text('first'), findsOneWidget);
 34        await tap('Del');
 35        expect(find.text('third'), findsNothing);
 36        await tap('Clear');
 37        expect(find.text('Список пуст'), findsOneWidget);
 38        expect(tester.takeException(), isNull);
~~~

Проверяются действия над списком, переход между состояниями выбора и текст на экране. Индекс важен, когда в списке есть одинаковые подписи. expect сопоставляет наблюдаемое с ожидаемым. findsOneWidget требует ровно одно совпадение, findsNothing — ни одного. Это проверка Flutter, она не запускает Android Activity.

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

### Строки 7–16

~~~text
  7          android:text="@string/app_name" android:textSize="22sp" android:textColor="#16354B" />
  8      <ListView android:id="@+id/items" android:layout_width="match_parent" android:layout_height="0dp" android:layout_weight="1" android:choiceMode="singleChoice" />
  9      <EditText android:id="@+id/value" android:layout_width="match_parent" android:layout_height="wrap_content" android:hint="Новая строка" android:inputType="text" android:maxLength="48" android:singleLine="true" android:imeOptions="actionDone" android:minHeight="52dp" />
 10      <LinearLayout android:orientation="horizontal" android:layout_width="match_parent" android:layout_height="wrap_content">
 11          <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Add" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:id="@+id/add" android:onClick="add"  />
 12          <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Edit" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:id="@+id/edit" android:onClick="edit"  />
 13          <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Del" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:id="@+id/delete" android:onClick="delete"  />
 14          <Button android:layout_width="0dp" android:layout_height="wrap_content" android:text="Clear" android:textAllCaps="false" android:minWidth="0dp" android:padding="4dp" android:layout_weight="1" android:id="@+id/clear" android:onClick="clear"  />
 15      </LinearLayout>
 16  </LinearLayout>
~~~

Режим одиночного выбора позволяет выделить одну строку. Адаптер использует отдельный макет item.xml. Его корневой TextView получает текст элемента, а фон реагирует на выделение.

## Самопроверка

**Почему нельзя удалять по тексту?**

У двух одинаковых строк совпадает текст. Удаление по значению могло бы убрать первую, хотя пользователь выбрал вторую.

**Что произойдёт при удалении последней строки без select(−1)?**

Индекс останется равен новой длине, а допустимые индексы заканчиваются на длине минус один. Следующее редактирование может завершиться RangeError.
