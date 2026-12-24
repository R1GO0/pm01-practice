import 'package:flutter/material.dart';

void main() => runApp(const Practice());

class Practice extends StatelessWidget {
  const Practice({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        debugShowCheckedModeBanner: false,
        title: 'Звёздочки и копирование',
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
  String first = 'TextView1', second = 'TextView2';
  Widget line(String text) => Expanded(
      flex: 2,
      child: Container(
          width: double.infinity,
          color: const Color(0xffe6eff5),
          padding: const EdgeInsets.all(12),
          margin: const EdgeInsets.only(bottom: 8),
          child: SingleChildScrollView(
              child: Text(text, style: const TextStyle(fontSize: 20)))));
  @override
  Widget build(BuildContext context) => Scaffold(
        backgroundColor: const Color(0xfff8fafc),
        appBar: AppBar(
            title: const Text('Звёздочки и копирование'),
            backgroundColor: const Color(0xfff8fafc)),
        body: SafeArea(
          child: Align(
              alignment: Alignment.topCenter,
              child: ConstrainedBox(
                  constraints: const BoxConstraints(maxWidth: 620),
                  child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: Column(
                          crossAxisAlignment: CrossAxisAlignment.stretch,
                          children: [
                            line(first),
                            line(second),
                            Expanded(
                                child: FilledButton(
                                    onPressed: () =>
                                        setState(() => first += '*'),
                                    child: const Text('Add *'))),
                            const SizedBox(height: 8),
                            Expanded(
                                child: OutlinedButton(
                                    onPressed: () =>
                                        setState(() => second = first),
                                    child: const Text('Copy')))
                          ])))),
        ),
      );
}
