import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:pm01_practice/main.dart';
import 'package:pm01_practice/tasks.dart';

void main() {
  test('Все примеры и ошибочные данные', () {
    const answers = [
      'P = 12',
      'P = 18',
      ' = 7',
      '37,69911184',
      'нанаб',
      '7,6498366',
      '-0,83205029',
      'ряда = 15'
    ];
    for (int i = 0; i < answers.length; i++) {
      expect(solve(i, exercises[i].example), contains(answers[i]));
    }
    expect(solve(7, '1,7 0,000001'), contains('32'));
    expect(solve(6, '0'), 'F(x) = 1');
    expect(solve(3, 'q\n2 3'), contains('2. S'));
    expect(() => solve(6, '10.001'), throwsFormatException);
    expect(() => solve(2, '0 1 2'), throwsFormatException);
    expect(() => solve(5, '1 2 3'), throwsFormatException);
  });
  for (final size in [const Size(360, 740), const Size(1280, 800)]) {
    testWidgets('Ввод, ошибка и переключение $size', (tester) async {
      tester.view.devicePixelRatio = 1;
      tester.view.physicalSize = size;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(const Practice());
      await tester.tap(find.text('Вычислить'));
      await tester.pumpAndSettle();
      expect(find.textContaining('P = 12'), findsOneWidget);
      await tester.enterText(find.byType(TextField), '3 4 180');
      await tester.tap(find.text('Вычислить'));
      await tester.pumpAndSettle();
      expect(find.textContaining('Нужны положительные'), findsOneWidget);
      expect(find.textContaining('P = 12'), findsNothing);
      await tester.tap(find.text('Вернуть пример'));
      await tester.pumpAndSettle();
      await tester.tap(find.byType(DropdownButton<int>));
      await tester.pumpAndSettle();
      await tester.tap(find.text('Строки').last);
      await tester.pumpAndSettle();
      await tester.tap(find.text('Обработать'));
      await tester.pumpAndSettle();
      expect(find.textContaining('нанаб'), findsOneWidget);
    });
  }
}
