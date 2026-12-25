# Билет №19 · ПМ.01

[Построчный разбор всех трёх заданий, 24 страницы](Lines19.pdf) · [Разбор и контрольные примеры](Ticket19.pdf)

1. C# — открыть CSharp/Ticket19.sln в Visual Studio 2022 с .NET 8, выбрать Desktop и нажать F5. Или запустить Start.cmd. Форма открывается через Form1.cs → Просмотреть конструктор. Core собирается в отдельную DLL.
2. Android — открыть папку Android в Android Studio. JDK 17, Android SDK 35. После синхронизации Gradle запустить app на устройстве или эмуляторе. Первый запуск может потребовать интернет.
3. C++ — открыть Cpp/Practice.sln, x64, Ctrl+F5. Нужны MSVC v143 и Windows SDK. Альтернатива — в Developer Command Prompt открыть Cpp, выполнить build.cmd и Practice.exe. Рабочая папка Cpp, входные кадры в input. Программа перезаписывает три файла в output.

Самопроверка формы из корня архива — dotnet run --project CSharp/Desktop -- --check

