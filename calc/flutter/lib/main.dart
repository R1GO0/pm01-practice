import 'package:flutter/material.dart';

void main() => runApp(const Practice());

class Practice extends StatelessWidget {
  const Practice({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        debugShowCheckedModeBanner: false,
        title: 'Калькулятор',
        theme: ThemeData(
            useMaterial3: true,
            colorSchemeSeed: const Color(0xff12577b),
            inputDecorationTheme:
                const InputDecorationTheme(border: OutlineInputBorder())),
        home: const Exercise(),
      );
}

class Exercise extends StatefulWidget {
  const Exercise({super.key});
  @override
  State<Exercise> createState() => _ExerciseState();
}

class _ExerciseState extends State<Exercise> {
  final a = TextEditingController(), b = TextEditingController();
  String result = 'Результат';
  @override
  void dispose() {
    a.dispose();
    b.dispose();
    super.dispose();
  }

  void calculate(String op) {
    final x = int.tryParse(a.text.trim(), radix: 10),
        y = int.tryParse(b.text.trim(), radix: 10);
    setState(() {
      if (x == null ||
          y == null ||
          x < -1000000 ||
          x > 1000000 ||
          y < -1000000 ||
          y > 1000000) {
        result = 'Введите целые числа от −1 000 000 до 1 000 000';
        return;
      }
      if (op == '/' && y == 0) {
        result = 'Делить на ноль нельзя';
        return;
      }
      final String value;
      switch (op) {
        case '+':
          value = (x + y).toString();
          break;
        case '-':
          value = (x - y).toString();
          break;
        case '*':
          value = (x * y).toString();
          break;
        default:
          final rounded = (x.abs() * 100000000 + y.abs() ~/ 2) ~/ y.abs();
          final digits = rounded.toString().padLeft(9, '0');
          final cut = digits.length - 8;
          value = ((x * y < 0 ? '-' : '') +
                  digits.substring(0, cut) +
                  '.' +
                  digits.substring(cut))
              .replaceFirst(RegExp(r'\.?0+$'), '');
      }
      result = '$x $op $y = $value';
    });
  }

  Widget field(TextEditingController c, String label) => TextField(
      controller: c,
      keyboardType: const TextInputType.numberWithOptions(signed: true),
      decoration: InputDecoration(labelText: label),
      onChanged: (_) => setState(() => result = 'Результат'));
  @override
  Widget build(BuildContext context) => Scaffold(
        backgroundColor: const Color(0xfff8fafc),
        appBar: AppBar(
            title: const Text('Калькулятор'),
            backgroundColor: const Color(0xfff8fafc)),
        body: SafeArea(
          child: Align(
              alignment: Alignment.topCenter,
              child: ConstrainedBox(
                  constraints: const BoxConstraints(maxWidth: 620),
                  child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: ListView(children: [
                        field(a, 'Первое число'),
                        const SizedBox(height: 16),
                        field(b, 'Второе число'),
                        const SizedBox(height: 16),
                        for (final pair in ['+-', '*/'])
                          Row(children: [
                            for (final op in pair.split(''))
                              Expanded(
                                  child: Padding(
                                      padding: const EdgeInsets.all(4),
                                      child: FilledButton(
                                          onPressed: () => calculate(op),
                                          child: Text(op,
                                              style: const TextStyle(
                                                  fontSize: 24)))))
                          ]),
                        const SizedBox(height: 16),
                        Semantics(
                            liveRegion: true,
                            child: Text(result,
                                style: Theme.of(context).textTheme.titleLarge))
                      ])))),
        ),
      );
}
