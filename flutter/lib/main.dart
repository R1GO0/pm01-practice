import 'package:flutter/material.dart';

void main() => runApp(const Practice());

class Practice extends StatelessWidget {
  const Practice({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        debugShowCheckedModeBanner: false,
        title: 'Редактор списка',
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
  final values = ['first', 'second'];
  int selected = -1;
  String? error;
  @override
  void dispose() {
    input.dispose();
    super.dispose();
  }

  void select(int index) {
    selected = index;
    error = null;
    input.text = index < 0 ? '' : values[index];
  }

  void update(String action) {
    setState(() {
      final s = input.text.trim();
      if ((action == 'Add' || action == 'Edit') && s.isEmpty) {
        error = 'Введите строку';
        return;
      }
      switch (action) {
        case 'Add':
          values.add(s);
          select(-1);
          break;
        case 'Edit':
          values[selected] = s;
          select(selected);
          break;
        case 'Del':
          values.removeAt(selected);
          select(-1);
          break;
        case 'Clear':
          values.clear();
          select(-1);
          break;
      }
    });
  }

  @override
  Widget build(BuildContext context) => Scaffold(
        backgroundColor: const Color(0xfff8fafc),
        appBar: AppBar(
            title: const Text('Редактор списка'),
            backgroundColor: const Color(0xfff8fafc)),
        body: SafeArea(
          child: Align(
              alignment: Alignment.topCenter,
              child: ConstrainedBox(
                  constraints: const BoxConstraints(maxWidth: 620),
                  child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: Column(children: [
                        Expanded(
                            child: values.isEmpty
                                ? const Center(child: Text('Список пуст'))
                                : ListView.builder(
                                    itemCount: values.length,
                                    itemBuilder: (_, i) => ListTile(
                                        title: Text(values[i]),
                                        selected: selected == i,
                                        selectedTileColor:
                                            const Color(0xffd0eafb),
                                        onTap: () =>
                                            setState(() => select(i))))),
                        const SizedBox(height: 12),
                        TextField(
                            controller: input,
                            decoration: InputDecoration(
                                labelText: 'Строка', errorText: error)),
                        const SizedBox(height: 12),
                        Row(children: [
                          for (final action in ['Add', 'Edit', 'Del', 'Clear'])
                            Expanded(
                                child: TextButton(
                                    style: TextButton.styleFrom(
                                        padding: const EdgeInsets.symmetric(
                                            horizontal: 4)),
                                    onPressed: selected < 0 &&
                                            (action == 'Del' ||
                                                action == 'Edit')
                                        ? null
                                        : () => update(action),
                                    child: Text(action)))
                        ])
                      ])))),
        ),
      );
}
