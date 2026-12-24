import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:study_list/main.dart';

void main() {
  for (final size in [const Size(360, 740), const Size(1280, 800)]) {
    testWidgets('Редактор списка $size', (tester) async {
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

      expect(
          tester
              .widget<TextButton>(find.widgetWithText(TextButton, 'Edit'))
              .onPressed,
          isNull);
      await enter('first');
      await tap('Add');
      await tester.tap(find.text('first').last);
      await tester.pumpAndSettle();
      await enter('third');
      await tap('Edit');
      expect(find.text('first'), findsOneWidget);
      await tap('Del');
      expect(find.text('third'), findsNothing);
      await tap('Clear');
      expect(find.text('Список пуст'), findsOneWidget);
      expect(tester.takeException(), isNull);
    });
  }
}
