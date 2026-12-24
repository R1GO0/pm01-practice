# Четыре кнопки

**[Разбор кода по строкам и вопросы на защите](DEFENSE.md)**

Меняется только подпись нажатой кнопки.

## Что открыть

- **Android Studio, Java и XML.** Открой папку [android-java](android-java), дождись синхронизации Gradle и нажми Run. Нужны JDK 17 или 21, Android SDK 35 и эмулятор либо устройство с Android 6+. Основное — [MainActivity.java](android-java/app/src/main/java/org/pm01/buttons/MainActivity.java) и [activity_main.xml](android-java/app/src/main/res/layout/activity_main.xml).
- **Flutter.** Открой [flutter](flutter). Из этой папки выполни flutter pub get и flutter run -d windows. Для телефона укажи ID из flutter devices. Логика в [lib/main.dart](flutter/lib/main.dart), проверки — flutter test. Для Windows нужны компоненты Visual Studio для C++.
- При первом запуске Gradle и Flutter могут потребовать интернет. В методичке показаны Android Views и Java. Допустимость Flutter стоит уточнить у преподавателя.

## Как это работает

В Java тексты заданы в strings.xml, а все четыре кнопки получают один слушатель в onCreate. Параметр View указывает на источник. Во Flutter одно действие меняет элемент списка по индексу.

## Контрольный пример

Нажми Btn2, затем Btn4. У них появится ***, а Btn1 и Btn3 сохранят подписи. Повторный щелчок ничего не меняет.
