# Цвета текста и фона

**[Разбор кода по строкам и вопросы на защите](DEFENSE.md)**

Три длинные кнопки задают цвета двух надписей. Три короткие меняют фон экрана.

## Что открыть

- **Android Studio, Java и XML.** Открой папку [android-java](android-java), дождись синхронизации Gradle и нажми Run. Нужны JDK 17 или 21, Android SDK 35 и эмулятор либо устройство с Android 6+. Основное — [MainActivity.java](android-java/app/src/main/java/org/pm01/colors/MainActivity.java) и [activity_main.xml](android-java/app/src/main/res/layout/activity_main.xml).
- **Flutter.** Открой [flutter](flutter). Из этой папки выполни flutter pub get и flutter run -d windows. Для телефона укажи ID из flutter devices. Логика в [lib/main.dart](flutter/lib/main.dart), проверки — flutter test. Для Windows нужны компоненты Visual Studio для C++.
- При первом запуске Gradle и Flutter могут потребовать интернет. В методичке показаны Android Views и Java. Допустимость Flutter стоит уточнить у преподавателя.

## Как это работает

Фон экрана и оформление надписей хранятся отдельно. В Android заданы цвета в colors.xml и две группы обработчиков. Во Flutter виджеты перестраиваются после setState. Цветовые пары взяты из образца.

## Контрольный пример

Нажми Yellow - Blue, затем Blue. Обе надписи сохранят жёлтый фон. Проверь Red - Green, Black - White и остальные короткие кнопки.
