import 'package:flutter/material.dart';

void main() => runApp(const Practice());

class Practice extends StatelessWidget {
  const Practice({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        debugShowCheckedModeBanner: false,
        title: 'Цвета текста и фона',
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
  Color pageColor = const Color(0xfff8fafc),
      background = const Color(0xffe6eff5),
      ink = Colors.black;
  static const red = Color(0xffb00000), blue = Color(0xff154596);
  Widget paint(String name, Color bg, Color fg, {bool page = false}) => Padding(
      padding: const EdgeInsets.all(4),
      child: FilledButton(
          style: FilledButton.styleFrom(
              backgroundColor: bg,
              foregroundColor: fg,
              minimumSize: const Size(0, 52),
              padding: const EdgeInsets.symmetric(horizontal: 8)),
          onPressed: () => setState(() {
                if (page) {
                  pageColor = bg;
                } else {
                  background = bg;
                  ink = fg;
                }
              }),
          child: Text(name)));
  @override
  Widget build(BuildContext context) => Scaffold(
        backgroundColor: pageColor,
        appBar: AppBar(
            title: const Text('Цвета текста и фона'),
            backgroundColor: const Color(0xfff8fafc)),
        body: SafeArea(
          child: Align(
              alignment: Alignment.topCenter,
              child: ConstrainedBox(
                  constraints: const BoxConstraints(maxWidth: 620),
                  child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: ListView(children: [
                        for (final s in ['TextView1', 'TextView2'])
                          Container(
                              key: ValueKey(s),
                              color: background,
                              padding: const EdgeInsets.all(16),
                              margin: const EdgeInsets.all(4),
                              child: Text(s,
                                  style: TextStyle(color: ink, fontSize: 20))),
                        paint('Red - Green', red, const Color(0xff87ff88)),
                        paint('Yellow - Blue', Colors.yellow, blue),
                        paint('Black - White', Colors.black, Colors.white),
                        Row(children: [
                          Expanded(
                              child:
                                  paint('Red', red, Colors.white, page: true)),
                          Expanded(
                              child: paint('Blue', blue, Colors.white,
                                  page: true)),
                          Expanded(
                              child: paint('Black', Colors.black, Colors.white,
                                  page: true))
                        ])
                      ])))),
        ),
      );
}
