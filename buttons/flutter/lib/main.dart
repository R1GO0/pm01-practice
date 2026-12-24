import 'package:flutter/material.dart';

void main() => runApp(const Practice());

class Practice extends StatelessWidget {
  const Practice({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        debugShowCheckedModeBanner: false,
        title: 'Четыре кнопки',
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
  final labels = ['Btn1', 'Btn2', 'Btn3', 'Btn4'];
  void mark(int index) => setState(() => labels[index] = '***');
  @override
  Widget build(BuildContext context) => Scaffold(
        backgroundColor: const Color(0xfff8fafc),
        appBar: AppBar(
            title: const Text('Четыре кнопки'),
            backgroundColor: const Color(0xfff8fafc)),
        body: SafeArea(
          child: Align(
              alignment: Alignment.topCenter,
              child: ConstrainedBox(
                  constraints: const BoxConstraints(maxWidth: 620),
                  child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: ListView(children: [
                        for (int i = 0; i < labels.length; i++)
                          Padding(
                              padding: const EdgeInsets.only(bottom: 12),
                              child: SizedBox(
                                  height: 56,
                                  child: FilledButton(
                                      onPressed: () => mark(i),
                                      child: Text(labels[i]))))
                      ])))),
        ),
      );
}
