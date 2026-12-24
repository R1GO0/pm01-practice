# Калькулятор

**[Разбор кода по строкам и вопросы на защите](DEFENSE.md)**

Введи два целых числа и нажми кнопку операции. Ответ содержит оба операнда и знак действия.

## Что открыть

- **Android Studio, Java и XML.** Открой папку [android-java](android-java), дождись синхронизации Gradle и нажми Run. Нужны JDK 17 или 21, Android SDK 35 и эмулятор либо устройство с Android 6+. Основное — [MainActivity.java](android-java/app/src/main/java/org/pm01/calc/MainActivity.java) и [activity_main.xml](android-java/app/src/main/res/layout/activity_main.xml).
- **Flutter.** Открой [flutter](flutter). Из этой папки выполни flutter pub get и flutter run -d windows. Для телефона укажи ID из flutter devices. Логика в [lib/main.dart](flutter/lib/main.dart), проверки — flutter test. Для Windows нужны компоненты Visual Studio для C++.
- При первом запуске Gradle и Flutter могут потребовать интернет. В методичке показаны Android Views и Java. Допустимость Flutter стоит уточнить у преподавателя.

## Как это работает

Строки преобразуются в целые. Диапазон ввода в обеих версиях ограничен числами от −1 000 000 до 1 000 000. При делении допускается дробный ответ, округлённый до 8 знаков. В Java можно поставить точку останова в calculate и отфильтровать Logcat по PM01.

## Контрольный пример

Проверь 4 * 7 = 28, 4 - 7 = -3, 1 / 2 = 0.5. Деление на ноль и пустой ввод дают сообщение, после исправления можно продолжить.
