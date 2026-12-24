# Практикум Flutter · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[tasks.dart](#tasksdart) · [main.dart](#maindart) · [widget_test.dart](#widget_testdart) · [Самопроверка](#самопроверка)

## tasks.dart

Файл в архиве — «lib/tasks.dart».

### Строки 1–47

~~~text
  1  import 'dart:math';
  2  import 'package:flutter/widgets.dart' show StringCharacters;
  4  class Exercise {
  5    final String title, hint, example;
  6    const Exercise(this.title, this.hint, this.example);
  9  const exercises = [
 10    Exercise(
 11        'Две стороны и угол',
 12        'Введите a, b и угол между ними в градусах. Третью сторону найдём по теореме косинусов.',
 13        '3 4 90'),
 14    Exercise(
 15        'Сторона и два угла',
 16        'Введите c и два прилежащих угла в градусах. Для остальных сторон нужна теорема синусов.',
 17        '6 60 60'),
 18    Exercise(
 19        'Среднее кратных',
 20        'Первое число — делитель k, затем элементы массива. Разделяйте числа пробелами.',
 21        '3 3 4 6 8 12'),
 22    Exercise(
 23        'Цилиндры',
 24        'Вставьте содержимое файла. Каждая строка задаёт радиус и высоту через пробел.',
 25        '2 3\n1,5 4'),
 26    Exercise(
 27        'Строки',
 28        'Сравните обратный порядок и первые вхождения символов. Регистр важен.',
 29        'банан'),
 30    Exercise(
 31        'Формула Герона',
 32        'Введите три стороны. Сначала проверим каждое неравенство треугольника.',
 33        '3,2 6 4,8'),
 34    Exercise(
 35        'Кусочная функция',
 36        'Введите x от −10 до 10. Попробуйте поменять знак и проверьте отдельно ноль.',
 37        '-1,5'),
 38    Exercise(
 39        'Логарифм рядом',
 40        'Введите x ≥ 1 и точность от 0 до 1 без границ. Сравните результат со встроенным логарифмом.',
 41        '1,7 0,001'),
 42  ];
 44  String fmt(num value) => value
 45      .toStringAsFixed(8)
 46      .replaceFirst(RegExp(r'\.?0+$'), '')
 47      .replaceAll('.', ',');
~~~

show ограничивает импорт расширением для работы с текстовыми элементами. Exercise объединяет название, подсказку и пример. const позволяет задать неизменяемый каталог. Порядок записей важен — индекс передаётся в solve.

### Строки 48–62

~~~text
 48  void require(bool ok, String message) {
 49    if (!ok) throw FormatException(message);
 52  List<double> numbers(String raw, int count) {
 53    final parts = raw.trim().split(RegExp(r'\s+'));
 54    require(parts.length == count, 'Введите чисел через пробел — $count');
 55    return parts.map((s) {
 56      final x = double.tryParse(s.replaceAll(',', '.'));
 57      if (x == null || !x.isFinite)
 58        throw const FormatException('Проверьте запись числа');
 59      return x;
 60    }).toList();
~~~

require превращает невыполненное условие в FormatException. Разбор сначала отделяет токены по любому количеству пробельных символов и сверяет число аргументов. tryParse позволяет диагностировать ошибку без аварийного завершения. isFinite исключает NaN и бесконечность.

### Строки 63–69

~~~text
 63  String solve(int id, String input) {
 64    if (id == 4) {
 65      final chars = input.characters;
 66      return 'Обратно → ${chars.toList().reversed.join()}\nБез повторов → ${chars.toSet().join()}';
 68    require(input.trim().isNotEmpty, 'Заполните поле');
 69    switch (id) {
~~~

Ветка текста стоит до обязательной проверки непустого числового ввода. characters сохраняет составные символы. reversed меняет порядок, toSet оставляет первые вхождения, join собирает строку.

### Строки 70–76

~~~text
 70      case 0:
 71        final [a, b, g] = numbers(input, 3);
 72        require(a > 0 && b > 0 && g > 0 && g < 180,
 73            'Нужны положительные стороны и угол между 0° и 180°');
 74        final rad = g * pi / 180;
 75        final c = sqrt(a * a + b * b - 2 * a * b * cos(rad));
 76        return 'S = ${fmt(a * b * sin(rad) / 2)}\nP = ${fmt(a + b + c)}';
~~~

Деструктуризация списка связывает три числа с a, b, g. Угол вводится в градусах, а sin и cos работают с радианами. Для 3, 4, 90 восстановленная сторона 5, площадь 6.

### Строки 77–84

~~~text
 77      case 1:
 78        final [c, alpha, beta] = numbers(input, 3);
 79        require(c > 0 && alpha > 0 && beta > 0 && alpha + beta < 180,
 80            'Проверьте сторону и сумму углов');
 81        final g = (180 - alpha - beta) * pi / 180;
 82        final a = c * sin(alpha * pi / 180) / sin(g);
 83        final b = c * sin(beta * pi / 180) / sin(g);
 84        return 'S = ${fmt(a * b * sin(g) / 2)}\nP = ${fmt(a + b + c)}';
~~~

Вторая задача вычисляет третий угол. Сумма первых двух строго меньше 180°, иначе знаменатель sin(g) может оказаться нулевым. По теореме синусов известная сторона делится на синус противолежащего угла.

### Строки 85–97

~~~text
 85      case 2:
 86        final values = input.trim().split(RegExp(r'\s+')).map((s) {
 87          final n = int.tryParse(s);
 88          if (n == null || n < -2147483648 || n > 2147483647)
 89            throw const FormatException('Нужны целые числа int32');
 90          return n;
 91        }).toList();
 92        final k = values.first;
 93        require(k != 0, 'Делитель не может быть нулём');
 94        final selected = values.skip(1).where((v) => v % k == 0).toList();
 95        if (selected.isEmpty) return 'Нет кратных. По условию вернём 0';
 96        final sum = selected.reduce((a, b) => a + b);
 97        return 'Кратные → ${selected.join(' ')}\n$sum / ${selected.length} = ${fmt(sum / selected.length)}';
~~~

Первый токен — делитель. Значения проверяются на диапазон int32. skip исключает делитель из данных. where отбирает числа с нулевым остатком. Пустую выборку надо обработать до reduce, поскольку у неё нет первого элемента.

### Строки 98–111

~~~text
 98      case 3:
 99        final output = <String>[];
100        for (final line in input.trim().split('\n')) {
101          final n = output.length + 1;
102          try {
103            final [r, h] = numbers(line, 2);
104            require(r > 0 && h > 0, 'Радиус и высота должны быть положительными');
105            final area = pi * r * r;
106            output.add(
107                '$n. S осн. = ${fmt(area)}\nS бок. = ${fmt(2 * pi * r * h)}\nV = ${fmt(area * h)}');
108          } on FormatException catch (e) {
109            output.add('$n. ${e.message}');
~~~

У каждого цилиндра собственный try. После ошибки текст добавляется в output и обработка следующих строк продолжается. Площадь круга πr², боковая поверхность 2πrh, объём πr²h.

### Строки 112–118

~~~text
112        return output.join('\n\n');
113      case 5:
114        final [a, b, c] = numbers(input, 3);
115        require(a > 0 && b > 0 && c > 0, 'Все стороны должны быть больше нуля');
116        require(
117            a + b > c && a + c > b && b + c > a, 'Треугольник нельзя построить');
118        final p = (a + b + c) / 2;
~~~

Для формулы Герона проверяем все три неравенства одновременно. Отдельная проверка положительности отличает неверную длину от невозможной тройки. p — половина периметра.

### Строки 119–126

~~~text
119        return 'p = ${fmt(p)}\nS = ${fmt(sqrt(p * (p - a) * (p - b) * (p - c)))}';
120      case 6:
121        final x = numbers(input, 1).first;
122        require(
123            x >= -10 && x <= 10, 'Функция не определена за пределами [−10, 10]');
124        final value = x > 0
125            ? x * x - 1
126            : x == 0
~~~

Во вложенном условном выражении сначала проверяется знак, затем ноль. Граница области включена. При x = 0 результат 1, но сразу справа результат близок к −1.

### Строки 127–139

~~~text
127                ? 1
128                : x / sqrt(x * x + 1);
129        return 'F(x) = ${fmt(value)}';
130      case 7:
131        final [x, eps] = numbers(input, 2);
132        require(x >= 1 && eps > 0 && eps < 1, 'Нужны x ≥ 1 и 0 < eps < 1');
133        double y = x, factor = 1;
134        while (y > 1.8) {
135          y = sqrt(y);
136          factor *= 2;
138        final t = y - 1;
139        double term = factor * t, sum = term;
~~~

Корни уменьшают аргумент, каждый корень компенсируется удвоением коэффициента. Для y ≤ 1,8 величина t = y − 1 не превышает 0,8. Следующий член получается сменой знака и умножением на t × k/(k+1).

### Строки 140–151

~~~text
140        for (int k = 1; k < 5000000; k++) {
141          final next = -term * t * k / (k + 1);
142          sum += next;
143          if ((next - term).abs() < eps)
144            return 'Сумма = ${fmt(sum)}\nln(x) = ${fmt(log(x))}\nЧленов ряда = ${k + 1}';
145          term = next;
147        throw const FormatException('Задайте большее значение eps');
148      default:
149        throw ArgumentError.value(id);
~~~

Сравниваются два соседних члена, поэтому term нельзя перезаписать до вычисления разности. Подсчёт k+1 учитывает начальный член. Вызов log служит эталоном. default ловит неизвестный номер задания.

## main.dart

Файл в архиве — «lib/main.dart».

### Строки 4–19

~~~text
  4  void main() => runApp(const Practice());
  6  class Practice extends StatelessWidget {
  7    const Practice({super.key});
  8    @override
  9    Widget build(BuildContext context) => MaterialApp(
 10          debugShowCheckedModeBanner: false,
 11          title: 'ПМ.01',
 12          theme: ThemeData(
 13              colorSchemeSeed: const Color(0xff12577b),
 14              scaffoldBackgroundColor: const Color(0xfff8fafc),
 15              useMaterial3: true),
 16          home: const Notebook(),
~~~

runApp монтирует корневой виджет. MaterialApp задаёт окружение. Само приложение может быть StatelessWidget, потому что меняющиеся данные принадлежат вложенному экрану.

### Строки 20–36

~~~text
 20  class Notebook extends StatefulWidget {
 21    const Notebook({super.key});
 22    @override
 23    State<Notebook> createState() => _NotebookState();
 26  class _NotebookState extends State<Notebook> {
 27    int task = 0;
 28    final input = TextEditingController(text: exercises.first.example);
 29    String? answer, error;
 31    @override
 32    void dispose() {
 33      input.dispose();
 34      super.dispose();
~~~

StatefulWidget задаёт конфигурацию, State переживает перестройки. Контроллер создаётся один раз. dispose освобождает его при удалении экрана. ? у строк допускает отсутствие результата.

### Строки 37–44

~~~text
 37    void select(int id) {
 38      setState(() {
 39        task = id;
 40        input.text = exercises[id].example;
 41        answer = error = null;
~~~

При выборе задания одновременно меняются номер и пример, предыдущий ответ и ошибка очищаются. setState помечает экран для новой сборки. Даже при повторном выборе того же номера можно восстановить пример.

### Строки 45–57

~~~text
 45    void calculate() {
 46      FocusScope.of(context).unfocus();
 47      setState(() {
 48        answer = error = null;
 49        try {
 50          answer = solve(task, input.text);
 51        } on FormatException catch (e) {
 52          error = e.message;
 57    @override
~~~

unfocus убирает фокус с ввода. solve получает номер и текст. Ветка on FormatException перехватывает ожидаемые проблемы пользователя. Предыдущее решение очищено до вычисления, поэтому не останется рядом с ошибкой.

### Строки 58–82

~~~text
 58    Widget build(BuildContext context) {
 59      final theme = Theme.of(context);
 60      return Scaffold(
 61        body: SafeArea(
 62            child: Align(
 63                alignment: Alignment.topCenter,
 64                child: ConstrainedBox(
 65                  constraints: const BoxConstraints(maxWidth: 640),
 66                  child: ListView(padding: const EdgeInsets.all(24), children: [
 67                    Text('ПМ.01   /   Практика',
 68                        style: theme.textTheme.titleMedium
 69                            ?.copyWith(color: theme.colorScheme.primary)),
 70                    const SizedBox(height: 16),
 71                    DropdownButton<int>(
 72                      value: task,
 73                      isExpanded: true,
 74                      itemHeight: 64,
 75                      items: [
 76                        for (int i = 0; i < exercises.length; i++)
 77                          DropdownMenuItem(
 78                              value: i,
 79                              child: Text(exercises[i].title,
 80                                  style: theme.textTheme.titleLarge,
 81                                  maxLines: 2,
 82                                  overflow: TextOverflow.ellipsis))
~~~

build выбирает данные текущего упражнения. Scaffold формирует экран, ограничения ширины и прокрутка позволяют использовать одну форму на телефоне и компьютере.

### Строки 83–131

~~~text
 83                      ],
 84                      onChanged: (v) {
 85                        if (v != null) select(v);
 86                      },
 87                    ),
 88                    const SizedBox(height: 16),
 89                    Text(exercises[task].hint, style: theme.textTheme.bodyLarge),
 90                    const SizedBox(height: 24),
 91                    TextField(
 92                      controller: input,
 93                      maxLines: task == 3 ? 5 : 1,
 94                      autocorrect: false,
 95                      decoration: InputDecoration(
 96                          labelText: task == 4 ? 'Строка' : 'Исходные данные',
 97                          border: const OutlineInputBorder(),
 98                          errorText: error,
 99                          errorMaxLines: 4),
100                      onSubmitted: (_) => calculate(),
101                      onChanged: (_) => setState(() {
102                        answer = error = null;
103                      }),
104                    ),
105                    const SizedBox(height: 16),
106                    Wrap(spacing: 12, runSpacing: 8, children: [
107                      FilledButton(
108                          onPressed: calculate,
109                          child: Text(task == 4 ? 'Обработать' : 'Вычислить')),
110                      TextButton(
111                          onPressed: () => select(task),
112                          child: const Text('Вернуть пример')),
113                    ]),
114                    if (answer != null) ...[
115                      const SizedBox(height: 28),
116                      const Divider(),
117                      const SizedBox(height: 12),
118                      Text('Результат', style: theme.textTheme.titleMedium),
119                      const SizedBox(height: 8),
120                      Semantics(
121                          liveRegion: true,
122                          child: SelectableText(answer!,
123                              style: theme.textTheme.titleLarge?.copyWith(
124                                  color: theme.colorScheme.primary,
125                                  height: 1.5))),
126                    ],
127                  ]),
128                ))),
~~~

Обработчики передаются как функции и срабатывают только при действии пользователя. Источник текста для вычисления — контроллер. После setState интерфейс строится с новым значением answer либо error.

## widget_test.dart

Файл в архиве — «test/widget_test.dart».

### Строки 6–20

~~~text
  6  void main() {
  7    test('Все примеры и ошибочные данные', () {
  8      const answers = [
  9        'P = 12',
 10        'P = 18',
 11        ' = 7',
 12        '37,69911184',
 13        'нанаб',
 14        '7,6498366',
 15        '-0,83205029',
 16        'ряда = 15'
 17      ];
 18      for (int i = 0; i < answers.length; i++) {
 19        expect(solve(i, exercises[i].example), contains(answers[i]));
~~~

Обычный test проверяет solve без интерфейса. Эталонные фрагменты расположены в том же порядке, что и упражнения. contains проверяет часть строки, поэтому не гарантирует правильность всей выдачи.

### Строки 21–27

~~~text
 21      expect(solve(7, '1,7 0,000001'), contains('32'));
 22      expect(solve(6, '0'), 'F(x) = 1');
 23      expect(solve(3, 'q\n2 3'), contains('2. S'));
 24      expect(() => solve(6, '10.001'), throwsFormatException);
 25      expect(() => solve(2, '0 1 2'), throwsFormatException);
 26      expect(() => solve(5, '1 2 3'), throwsFormatException);
~~~

Для ошибочных примеров передают функцию без аргументов, чтобы исключение возникло во время проверки throwsFormatException. Вызов solve до expect прервал бы тест раньше.

### Строки 28–33

~~~text
 28    for (final size in [const Size(360, 740), const Size(1280, 800)]) {
 29      testWidgets('Ввод, ошибка и переключение $size', (tester) async {
 30        tester.view.devicePixelRatio = 1;
 31        tester.view.physicalSize = size;
 32        addTearDown(tester.view.reset);
 33        await tester.pumpWidget(const Practice());
~~~

Два размера экрана дают две независимые проверки. При отношении пикселей 1 физические размеры равны логическим. addTearDown возвращает настройки после каждого сценария.

### Строки 34–53

~~~text
 34        await tester.tap(find.text('Вычислить'));
 35        await tester.pumpAndSettle();
 36        expect(find.textContaining('P = 12'), findsOneWidget);
 37        await tester.enterText(find.byType(TextField), '3 4 180');
 38        await tester.tap(find.text('Вычислить'));
 39        await tester.pumpAndSettle();
 40        expect(find.textContaining('Нужны положительные'), findsOneWidget);
 41        expect(find.textContaining('P = 12'), findsNothing);
 42        await tester.tap(find.text('Вернуть пример'));
 43        await tester.pumpAndSettle();
 44        await tester.tap(find.byType(DropdownButton<int>));
 45        await tester.pumpAndSettle();
 46        await tester.tap(find.text('Строки').last);
 47        await tester.pumpAndSettle();
 48        await tester.tap(find.text('Обработать'));
 49        await tester.pumpAndSettle();
 50        expect(find.textContaining('нанаб'), findsOneWidget);
~~~

tap имитирует действие, pumpAndSettle позволяет кадрам и анимациям завершиться. Проверяется как появление новой ошибки, так и исчезновение старого ответа. Переключение задания проверяет связь номера и примера.

## Самопроверка

**Что сломается при перестановке пунктов exercises?**

Пока switch опирается на позицию, новая подпись может вызвать старую формулу. Нужно одновременно изменить соответствие индексов и тесты.

**Почему не создать контроллер в build?**

При каждой перестройке создавался бы новый объект. Терялись бы введённый текст и выделение, а старые объекты пришлось бы отдельно освобождать.

**Почему одних проверок solve мало?**

Даже правильная формула не поможет, если кнопка передаёт неверный номер или поле не очищает старый результат. Эти ошибки видны при взаимодействии с экраном.
