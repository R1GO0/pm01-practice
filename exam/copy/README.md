# Звёздочки и копирование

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
