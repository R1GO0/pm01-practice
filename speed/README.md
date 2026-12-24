# Перевод скорости

**[Разбор кода по строкам и вопросы на защите](DEFENSE.md)**

Введи скорость в м/с. Calculate добавляет в историю одно вычисление, Clear очищает весь список.

## Что открыть

- **Android Studio, Java и XML.** Открой папку [android-java](android-java), дождись синхронизации Gradle и нажми Run. Нужны JDK 17 или 21, Android SDK 35 и эмулятор либо устройство с Android 6+. Основное — [MainActivity.java](android-java/app/src/main/java/org/pm01/speed/MainActivity.java) и [activity_main.xml](android-java/app/src/main/res/layout/activity_main.xml).
- **Flutter.** Открой [flutter](flutter). Из этой папки выполни flutter pub get и flutter run -d windows. Для телефона укажи ID из flutter devices. Логика в [lib/main.dart](flutter/lib/main.dart), проверки — flutter test. Для Windows нужны компоненты Visual Studio для C++.
- При первом запуске Gradle и Flutter могут потребовать интернет. В методичке показаны Android Views и Java. Допустимость Flutter стоит уточнить у преподавателя.

## Как это работает

За час проходит 3 600 секунд, а в километре 1 000 метров. Отсюда коэффициент 3,6. Адаптер создаётся один раз. В Java используется BigDecimal, а в Dart расчёт выполнен через целые разряды десятичной записи, чтобы не получить хвост из девяток.

## Контрольный пример

Введи 5, 2, 7 и получи 18, 7.2 и 25.2. Нажми Clear дважды. Проверь 0,5 → 1.8 и пустое поле.
