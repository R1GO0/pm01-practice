# ПМ.01 · Подготовка к квалификационному экзамену

[Скачать весь проект ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/main.zip) · [Открыть разбор в PDF](docs/PM01.pdf) · [Читать на GitHub](docs/guide.md) · [Скачать схемы Visio](docs/UML.vsdx)

В методичке для специальности 09.02.07 варианты 1–34 объединены в девять групп. Здесь решены все приведённые примеры, включая три задачи по UML и отдельное задание МДК 01.04. Точных условий каждого из 34 билетов в исходнике нет. Flutter добавлен для самостоятельной практики.

## Скачать одно задание

Выбери свой диапазон и нажми **Скачать ZIP**. Внутри только выбранный пример, его PDF с объяснениями и инструкция. Вход в GitHub не нужен.

| Варианты | Задание | Архив | Что открыть |
| --- | --- | --- | --- |
| **1–4** | [Треугольник по сторонам и углам](https://github.com/R1GO0/pm01-practice/tree/task-01-04) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-01-04.zip) | `Geometry.sln` |
| **5–8** | [Среднее чисел, кратных k](https://github.com/R1GO0/pm01-practice/tree/task-05-08) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-05-08.zip) | `Average.sln` |
| **9–12** | [Три диаграммы UML](https://github.com/R1GO0/pm01-practice/tree/task-09-12) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-09-12.zip) | `UML.vsdx` |
| **13–16** | [Цилиндры из файла](https://github.com/R1GO0/pm01-practice/tree/task-13-16) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-13-16.zip) | `Cylinder.sln` |
| **17–20** | [Класс для обработки строк](https://github.com/R1GO0/pm01-practice/tree/task-17-20) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-17-20.zip) | `Strings.sln` |
| **21–24** | [Формула Герона и тесты по путям](https://github.com/R1GO0/pm01-practice/tree/task-21-24) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-21-24.zip) | `Triangle.sln` |
| **25–28** | [Кусочная функция и MSTest](https://github.com/R1GO0/pm01-practice/tree/task-25-28) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-25-28.zip) | `Piecewise.sln` |
| **29–32** | [Логарифм рядом и протокол испытаний](https://github.com/R1GO0/pm01-practice/tree/task-29-32) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-29-32.zip) | `Logarithm.sln` |
| **33–34** | [Делегат и два наблюдателя](https://github.com/R1GO0/pm01-practice/tree/task-33-34) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-33-34.zip) | `Notifications.sln` |
| **МДК 01.04** | [Поиск файла на C++](https://github.com/R1GO0/pm01-practice/tree/task-cpp) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-cpp.zip) | `build.cmd` |
| **Дополнение** | [Flutter · 8 упражнений](https://github.com/R1GO0/pm01-practice/tree/task-flutter) | [**Скачать ZIP**](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-flutter.zip) | `README.md` |

Распакуй архив целиком. В проектах C# можно запустить `start.cmd` или открыть файл `.sln` в Visual Studio и нажать F5. Для 25–28 выбери запускаемый проект **Desktop**. В 9–12 схемы можно посмотреть и без Visio, в архиве есть PDF и PNG.

## Как запустить общий проект

1. Скачай ZIP и **распакуй целиком** в короткий путь, например `C:\Study\PM01`. Из окна архива проекты запускать не стоит.
2. Открой [PDF](docs/PM01.pdf). На первой странице нажми на строку своего диапазона. Попробуй решить контрольный пример самостоятельно.
3. Открой [PM01.sln](PM01.sln) в Visual Studio, назначь **Desktop** запускаемым проектом и нажми F5. Или запусти [start.cmd](start.cmd) из распакованной папки.
4. Выбери номер в списке. Данные уже подставлены. Сначала вычисли ответ, затем измени одно число так, чтобы проверить границу или ошибку.

## Где искать решение

| Варианты | Разбор в PDF | Реализация |
| --- | --- | --- |
| 1–4 | Стр. 2. Вход, выход, функции, теоремы косинусов и синусов | [Два способа задать треугольник](dotnet/Tasks/Triangles.cs) |
| 5–8 | Стр. 3. Контракт функции и пустая выборка | [Среднее кратных k](dotnet/Tasks/Multiples.cs) |
| 9–12 | Стр. 4–6. Учёба, приёмка книг, заказ со склада | [Прецеденты](docs/uml1.png), [последовательность](docs/uml2.png), [деятельность](docs/uml3.png) |
| 13–16 | Стр. 7. Файловый ввод, формулы, ошибки строк | [Цилиндры](dotnet/Tasks/Cylinders.cs), [входной файл](dotnet/Desktop/cylinders.txt) |
| 17–20 | Стр. 8. Методы класса, разворот и первые вхождения | [StringTools](dotnet/Tasks/StringTools.cs) |
| 21–24 | Стр. 9. Формула Герона и таблица путей | [Метод Heron](dotnet/Tasks/Triangles.cs) |
| 25–28 | Стр. 10. Классы эквивалентности и граничные значения | [Функция](dotnet/Tasks/Function.cs), [MSTest](dotnet/Tests/PracticeTests.cs) |
| 29–32 | Стр. 11–12. Сумма ряда и протокол испытаний | [Логарифм](dotnet/Tasks/LogSeries.cs), [форма](dotnet/Desktop/Program.cs) |
| 33–34 | Стр. 13. Подписка и отписка двух окон | [Делегат и наблюдатели](dotnet/Desktop/Observers.cs) |
| МДК 01.04 | Стр. 14. Консоль, поиск файла и флаги | [C++](cpp/main.cpp) |
| Дополнение | Стр. 15. Восемь упражнений Flutter | [Интерфейс](mobile/lib/main.dart), [расчёты](mobile/lib/tasks.dart), [запуск](mobile/README.md) |

## .NET 8 и Windows Forms

Нужны Windows и .NET SDK с поддержкой .NET 8 и Windows Desktop. В Visual Studio выбери рабочую нагрузку «Разработка классических приложений .NET». Команды выполняются из папки с PM01.sln.

```powershell
dotnet --list-sdks
dotnet run --project dotnet/Desktop
dotnet test dotnet/Tests
dotnet run --project dotnet/Desktop -- --check
```

Первая команда показывает SDK. Вторая открывает форму. Третья запускает 29 тестов MSTest. Последняя быстро открывает и закрывает формы, проверяет расчёты и подписчиков. Код завершения 0 означает успех.

**Если интернет ограничен.** Папки Desktop и Tasks обходятся без внешних пакетов NuGet. При установленных комплектах разработки .NET 8 запускай Desktop отдельно. Тестам MSTest нужны пакеты NuGet или заранее заполненный кэш. Для чтения PDF, картинок и исходников интернет после распаковки не нужен.

## C++ и Flutter

В Developer Command Prompt for VS с установленной разработкой классических приложений на C++ перейди в папку `cpp`. Выполни `build.cmd`, затем `FindFile.exe`. Введи `моё имя.txt` для проверки размера 3 байта. При запуске из Visual Studio создай пустой консольный проект, подключи main.cpp, включи C++17 и /utf-8. Файл ищется в текущей рабочей папке процесса.

Для Flutter перейди в [mobile](mobile). Выполни `flutter pub get`, затем `flutter run -d windows`. Для этого нужны Flutter SDK и компоненты Visual Studio для C++. Android требует отдельно настроенного SDK и эмулятора или устройства. Проверки — `flutter analyze` и `flutter test`. Сайт и веб-сервер для работы программ не нужны.

## Два места, где стоит перепроверить методичку

- По формуле Герона стороны 3,2, 6 и 4,8 дают √58,52 ≈ **7,65**. В исходной таблице указано 8,47.
- Напрямую ряд ln(x) из задания расходится при x > 2. В программе для x > 1,8 аргумент уменьшается с помощью ln(x) = 2·ln(√x). Для x = 1,7 исходный ряд используется без преобразования. Сравниваются два соседних слагаемых.

На экзаменационном компьютере используй материалы и доступ в интернет в пределах правил преподавателя.
