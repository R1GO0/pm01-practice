import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:study_copy/main.dart';

void main() {
  for (final size in [const Size(360, 740), const Size(1280, 800)]) {
    testWidgets('Звёздочки и копирование $size', (tester) async {
      tester.view.devicePixelRatio = 1;
      tester.view.physicalSize = size;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(const Practice());
      Future<void> tap(String s) async {
        await tester.tap(find.text(s));
        await tester.pumpAndSettle();
      }

      await tap('Add *');
      await tap('Add *');
      await tap('Copy');
      expect(find.text('TextView1**'), findsNWidgets(2));
      await tap('Add *');
      expect(find.text('TextView1**'), findsOneWidget);
      expect(tester.takeException(), isNull);
    });
  }
}
