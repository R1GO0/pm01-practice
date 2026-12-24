import 'package:flutter/material.dart';

void main() => runApp(const Practice());

class Practice extends StatelessWidget {
  const Practice({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        debugShowCheckedModeBanner: false,
        title: 'Перевод скорости',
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
  final input = TextEditingController();
  final history = <String>[];
  String? error;
  @override
  void dispose() {
    input.dispose();
    super.dispose();
  }

// Умножаем десятичную запись на 36 и сдвигаем разделитель ещё на один разряд.
  String convert(String raw) {
    final parts = raw.split('.');
    final places = (parts.length == 2 ? parts.last.length : 0) + 1;
    final digits = (BigInt.parse(parts.join()) * BigInt.from(36))
        .toString()
        .padLeft(places + 1, '0');
    final cut = digits.length - places;
    return (digits.substring(0, cut) + '.' + digits.substring(cut))
        .replaceFirst(RegExp(r'\.?0+$'), '');
  }

  void calculate() {
    final raw = input.text.trim().replaceAll(',', '.');
    if (!RegExp(r'^[0-9]+(\.[0-9]+)?$').hasMatch(raw)) {
      setState(() => error = 'Введите скорость, например 2,5');
      return;
    }
    setState(() {
      error = null;
      history.add('$raw м/с = ' + convert(raw) + ' км/ч');
    });
    input.selection =
        TextSelection(baseOffset: 0, extentOffset: input.text.length);
  }

  @override
  Widget build(BuildContext context) => Scaffold(
        backgroundColor: const Color(0xfff8fafc),
        appBar: AppBar(
            title: const Text('Перевод скорости'),
            backgroundColor: const Color(0xfff8fafc)),
        body: SafeArea(
          child: Align(
              alignment: Alignment.topCenter,
              child: ConstrainedBox(
                  constraints: const BoxConstraints(maxWidth: 620),
                  child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: Column(children: [
                        TextField(
                            controller: input,
                            maxLength: 48,
                            keyboardType: const TextInputType.numberWithOptions(
                                decimal: true),
                            decoration: InputDecoration(
                                labelText: 'Скорость, м/с',
                                counterText: '',
                                errorText: error),
                            onSubmitted: (_) => calculate()),
                        const SizedBox(height: 12),
                        Row(children: [
                          Expanded(
                              child: FilledButton(
                                  onPressed: calculate,
                                  child: const Text('Calculate'))),
                          const SizedBox(width: 8),
                          OutlinedButton(
                              onPressed: () => setState(() {
                                    history.clear();
                                    error = null;
                                  }),
                              child: const Text('Clear'))
                        ]),
                        const SizedBox(height: 16),
                        Expanded(
                            child: history.isEmpty
                                ? const Center(
                                    child: Text('Здесь появятся расчёты'))
                                : ListView.separated(
                                    itemCount: history.length,
                                    separatorBuilder: (_, index) =>
                                        const Divider(height: 1),
                                    itemBuilder: (_, index) =>
                                        ListTile(title: Text(history[index])))),
                      ])))),
        ),
      );
}
