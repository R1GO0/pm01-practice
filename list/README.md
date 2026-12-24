# Редактор списка

**[Разбор кода по строкам и вопросы на защите](DEFENSE.md)**

Добавляй, выбирай, изменяй и удаляй строки. Clear удаляет весь список.

## Что открыть

- **Android Studio, Java и XML.** Открой папку [android-java](android-java), дождись синхронизации Gradle и нажми Run. Нужны JDK 17 или 21, Android SDK 35 и эмулятор либо устройство с Android 6+. Основное — [MainActivity.java](android-java/app/src/main/java/org/pm01/list/MainActivity.java) и [activity_main.xml](android-java/app/src/main/res/layout/activity_main.xml).
- **Flutter.** Открой [flutter](flutter). Из этой папки выполни flutter pub get и flutter run -d windows. Для телефона укажи ID из flutter devices. Логика в [lib/main.dart](flutter/lib/main.dart), проверки — flutter test. Для Windows нужны компоненты Visual Studio для C++.
- При первом запуске Gradle и Flutter могут потребовать интернет. В методичке показаны Android Views и Java. Допустимость Flutter стоит уточнить у преподавателя.

## Как это работает

В начале выбрана позиция −1, поэтому Edit и Del выключены. Выбор копирует строку в поле и подсвечивает одну позицию. Изменение и удаление идут по индексу, поэтому две одинаковые строки не мешают друг другу. После удаления и очистки выбор сбрасывается.

## Контрольный пример

Добавь ещё одну строку first. Выбери именно последнюю, переименуй её в third. Удали её. После Clear кнопки Edit и Del снова недоступны.
