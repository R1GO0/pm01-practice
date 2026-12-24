import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:study_colors/main.dart';

void main() {
  for (final size in [const Size(360, 740), const Size(1280, 800)]) {
    testWidgets('Цвета текста и фона $size', (tester) async {
      tester.view.devicePixelRatio = 1;
      tester.view.physicalSize = size;
      addTearDown(tester.view.reset);
      await tester.pumpWidget(const Practice());
      Future<void> tap(String s) async {
        await tester.tap(find.text(s));
        await tester.pumpAndSettle();
      }

      await tap('Yellow - Blue');
      await tap('Blue');
      for (final s in ['TextView1', 'TextView2']) {
        expect(tester.widget<Container>(find.byKey(ValueKey(s))).color,
            Colors.yellow);
        expect(tester.widget<Text>(find.text(s)).style!.color,
            const Color(0xff154596));
      }
      expect(tester.widget<Scaffold>(find.byType(Scaffold)).backgroundColor,
          const Color(0xff154596));
      expect(tester.takeException(), isNull);
    });
  }
}
