import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:study_speed/main.dart';

void main() {
  for (final size in [const Size(360, 740), const Size(1280, 800)]) {
    testWidgets('Перевод скорости $size', (tester) async {
      tester.view.devicePixelRatio = 1;
      tester.view.physicalSize = size;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(const Practice());
      Future<void> tap(String s) async {
        await tester.tap(find.text(s));
        await tester.pumpAndSettle();
      }

      Future<void> enter(String s, [int index = 0]) async {
        await tester.enterText(find.byType(TextField).at(index), s);
        await tester.pump();
      }

      await enter('5');
      await tap('Calculate');
      await enter('2');
      await tap('Calculate');
      await enter('7');
      await tap('Calculate');
      for (final row in [
        '5 м/с = 18 км/ч',
        '2 м/с = 7.2 км/ч',
        '7 м/с = 25.2 км/ч'
      ]) {
        expect(find.text(row), findsOneWidget);
      }
      await tap('Clear');
      await tap('Clear');
      expect(find.text('Здесь появятся расчёты'), findsOneWidget);
      await enter('0,5');
      await tap('Calculate');
      expect(find.text('0.5 м/с = 1.8 км/ч'), findsOneWidget);
      await enter('');
      await tap('Calculate');
      expect(find.textContaining('Введите скорость'), findsOneWidget);
      expect(tester.takeException(), isNull);
    });
  }
}
