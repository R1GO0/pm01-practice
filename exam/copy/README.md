# Звёздочки и копирование

[Открыть схемы и протоколы испытаний](Practice.pdf)

**[Разбор кода по строкам и вопросы на защите](DEFENSE.md)**

Add * дописывает одну звезду к первой строке. Copy переносит её текущее содержимое во вторую.

## Что открыть

- **Android Studio, Java и XML.** Открой папку [android-java](android-java), дождись синхронизации Gradle и нажми Run. Нужны JDK 17 или 21, Android SDK 35 и эмулятор либо устройство с Android 6+. Основное — [MainActivity.java](android-java/app/src/main/java/org/pm01/copy/MainActivity.java) и [activity_main.xml](android-java/app/src/main/res/layout/activity_main.xml).
- **Flutter.** Открой [flutter](flutter). Из этой папки выполни flutter pub get и flutter run -d windows. Для телефона укажи ID из flutter devices. Логика в [lib/main.dart](flutter/lib/main.dart), проверки — flutter test. Для Windows нужны компоненты Visual Studio для C++.
- При первом запуске Gradle и Flutter могут потребовать интернет. В методичке показаны Android Views и Java. Допустимость Flutter стоит уточнить у преподавателя.

## Как это работает

В XML заданы два разных android:onClick. Их имена совпадают с публичными методами, принимающими View. Веса надписей и кнопок равны 2, 2, 1, 1. Во Flutter аналогом служит Expanded с flex.

## Контрольный пример

Нажми Add * дважды, затем Copy. В обеих строках должно быть TextView1**. Нажми Add * ещё раз. Вторая строка остаётся прежней.

## Оформление практикума

Для блок-схемы ориентиром служит [ГОСТ 19.701-90](https://protect.gost.ru/gost/details/0c85e066-f89e-433d-a6d3-b7f746bd0c7c). Для диаграмм моделей используется [UML 2.5.1](https://www.omg.org/spec/UML/2.5.1/About-UML). [ГОСТ 19.202-78](https://protect.gost.ru/gost/details/39373bf1-70a6-45f5-921e-790a58325275) касается программного документа «Спецификация», а [ГОСТ 19.301-79](https://protect.gost.ru/gost/details/b25e0645-091a-425b-8558-3e0c3ce37315) — программы и методики испытаний. В этом практикуме для функции и таблицы протокола принят формат преподавателя. Полный комплект ЕСПД здесь не заявлен.

[Блок-схема, методика и протокол в PDF](Practice.pdf) · [Заполняемый протокол в Markdown](TESTS.md)
