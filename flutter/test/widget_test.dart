import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:study_calc/main.dart';

void main() {
  for (final size in [const Size(360, 740), const Size(1280, 800)]) {
    testWidgets('Калькулятор $size', (tester) async {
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

      await enter('4');
      await enter('7', 1);
      await tap('*');
      expect(find.text('4 * 7 = 28'), findsOneWidget);
      await tap('-');
      expect(find.text('4 - 7 = -3'), findsOneWidget);
      await enter('0', 1);
      await tap('/');
      expect(find.text('Делить на ноль нельзя'), findsOneWidget);
      await enter('8', 1);
      await tap('/');
      expect(find.text('4 / 8 = 0.5'), findsOneWidget);
      expect(tester.takeException(), isNull);
    });
  }
}
