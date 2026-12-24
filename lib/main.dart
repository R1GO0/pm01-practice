import 'package:flutter/material.dart';
import 'tasks.dart';

void main() => runApp(const Practice());

class Practice extends StatelessWidget {
  const Practice({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        debugShowCheckedModeBanner: false,
        title: 'ПМ.01',
        theme: ThemeData(
            colorSchemeSeed: const Color(0xff12577b),
            scaffoldBackgroundColor: const Color(0xfff8fafc),
            useMaterial3: true),
        home: const Notebook(),
      );
}

class Notebook extends StatefulWidget {
  const Notebook({super.key});
  @override
  State<Notebook> createState() => _NotebookState();
}

class _NotebookState extends State<Notebook> {
  int task = 0;
  final input = TextEditingController(text: exercises.first.example);
  String? answer, error;

  @override
  void dispose() {
    input.dispose();
    super.dispose();
  }

  void select(int id) {
    setState(() {
      task = id;
      input.text = exercises[id].example;
      answer = error = null;
    });
  }

  void calculate() {
    FocusScope.of(context).unfocus();
    setState(() {
      answer = error = null;
      try {
        answer = solve(task, input.text);
      } on FormatException catch (e) {
        error = e.message;
      }
    });
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return Scaffold(
      body: SafeArea(
          child: Align(
              alignment: Alignment.topCenter,
              child: ConstrainedBox(
                constraints: const BoxConstraints(maxWidth: 640),
                child: ListView(padding: const EdgeInsets.all(24), children: [
                  Text('ПМ.01   /   Практика',
                      style: theme.textTheme.titleMedium
                          ?.copyWith(color: theme.colorScheme.primary)),
                  const SizedBox(height: 16),
                  DropdownButton<int>(
                    value: task,
                    isExpanded: true,
                    itemHeight: 64,
                    items: [
                      for (int i = 0; i < exercises.length; i++)
                        DropdownMenuItem(
                            value: i,
                            child: Text(exercises[i].title,
                                style: theme.textTheme.titleLarge,
                                maxLines: 2,
                                overflow: TextOverflow.ellipsis))
                    ],
                    onChanged: (v) {
                      if (v != null) select(v);
                    },
                  ),
                  const SizedBox(height: 16),
                  Text(exercises[task].hint, style: theme.textTheme.bodyLarge),
                  const SizedBox(height: 24),
                  TextField(
                    controller: input,
                    maxLines: task == 3 ? 5 : 1,
                    autocorrect: false,
                    decoration: InputDecoration(
                        labelText: task == 4 ? 'Строка' : 'Исходные данные',
                        border: const OutlineInputBorder(),
                        errorText: error,
                        errorMaxLines: 4),
                    onSubmitted: (_) => calculate(),
                    onChanged: (_) => setState(() {
                      answer = error = null;
                    }),
                  ),
                  const SizedBox(height: 16),
                  Wrap(spacing: 12, runSpacing: 8, children: [
                    FilledButton(
                        onPressed: calculate,
                        child: Text(task == 4 ? 'Обработать' : 'Вычислить')),
                    TextButton(
                        onPressed: () => select(task),
                        child: const Text('Вернуть пример')),
                  ]),
                  if (answer != null) ...[
                    const SizedBox(height: 28),
                    const Divider(),
                    const SizedBox(height: 12),
                    Text('Результат', style: theme.textTheme.titleMedium),
                    const SizedBox(height: 8),
                    Semantics(
                        liveRegion: true,
                        child: SelectableText(answer!,
                            style: theme.textTheme.titleLarge?.copyWith(
                                color: theme.colorScheme.primary,
                                height: 1.5))),
                  ],
                ]),
              ))),
    );
  }
}
