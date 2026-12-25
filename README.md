# ПМ.01 · Стандартное оформление Windows Forms

[Открыть схемы и протоколы испытаний](docs/PM01.pdf)

Открой [отдельные задания](WinForms) и запусти файл .sln нужного варианта. [Угадай число](exam/guess) находится в папке exam/guess. Общее решение — PM01.sln. Ссылки на ZIP отдельных веток ниже ведут к исходным версиям.

# ПМ.01 · Подготовка к квалификационному экзамену

**[Подготовка к защите — 33 разбора по строкам с вопросами и ответами](defense/README.md)** · [Вариант 21–24](defense/task-21-24.md)

[Скачать все материалы ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/main.zip) · [Открыть разбор в PDF](docs/PM01.pdf) · [Читать на GitHub](docs/guide.md) · [Скачать схемы Visio](docs/UML.vsdx)

В первой методичке для специальности 09.02.07 варианты 1–34 объединены в девять групп. Здесь решены все приведённые примеры, включая три задачи по UML и отдельное задание МДК 01.04. Точных условий каждого из 34 билетов в исходнике нет. В папке mobile есть восемь дополнительных упражнений на Flutter.

[Варианты 1–34](#скачать-одно-задание) · [Пример билета](#пример-билета) · [Мобильные проекты](#пять-мобильных-проектов) · [Системное программирование](#системное-программирование)

[Скачать 23 новых задания одним ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-all.zip) · [Открыть каталог новых решений](exam/README.md)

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

## Как открыть новые задания

В каждом задании есть исходники, объяснение алгоритма и контрольный пример в README.md. Распакуй ZIP целиком в короткую папку, например C:\Study. Нумерация системных примеров нужна для навигации и не обозначает номера билетов.

- **C#** — открой Guess.sln в Visual Studio с .NET 8 и нажми F5. Для запуска из папки есть start.cmd.
- **Мобильная разработка** — выбери одну папку. Для задания с ListView и EditText открой android-java в Android Studio. Для Flutter открой flutter и выполни команды «flutter pub get» и «flutter run -d windows». Для запуска на Android выбери подключённое устройство. Первая сборка может потребовать интернет. В методичках используется Java и XML. Уточни у преподавателя, принимается ли Flutter.
- **C++** — открой Practice.sln в Visual Studio 2022 с компонентами C++ и Windows SDK. Запуск без отладки — Ctrl+F5. Оставь input.txt рядом с проектом, если он есть в архиве.

## Пример билета

Эти три задания составляют один пример билета. Конвертер должен показать 18, 7.2 и 25.2 км/ч при вводе 5, 2 и 7 м/с. В задаче с каналом файл передают два процесса, а родитель получает одно уведомление на локальный почтовый ящик. Так в решении ограничена рассылка.

| МДК | Задание | Архив | Что открыть |
| --- | --- | --- | --- |
| 01.01 и 01.02 | [«Угадай число» за две минуты, модальные настройки](https://github.com/R1GO0/pm01-practice/tree/exam-guess) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-guess.zip) | Guess.sln |
| 01.03 | [Скорость из м/с в км/ч, история и очистка](https://github.com/R1GO0/pm01-practice/tree/exam-speed) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-speed.zip) | android-java или flutter |
| 01.04 | [Передача файла между двумя дочерними процессами](https://github.com/R1GO0/pm01-practice/tree/exam-pipe) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-pipe.zip) | Practice.sln |


## Пять мобильных проектов

| № | Задание | Архив | Что открыть |
| --- | --- | --- | --- |
| Проект 1 | [Четыре кнопки и общий обработчик нажатия](https://github.com/R1GO0/pm01-practice/tree/exam-buttons) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-buttons.zip) | android-java или flutter |
| Проект 2 | [Добавление звёздочек и копирование текста](https://github.com/R1GO0/pm01-practice/tree/exam-copy) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-copy.zip) | android-java или flutter |
| Проект 3 | [Изменение цветов текста и фона](https://github.com/R1GO0/pm01-practice/tree/exam-colors) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-colors.zip) | android-java или flutter |
| Проект 4 | [Калькулятор, проверка ввода и отладка](https://github.com/R1GO0/pm01-practice/tree/exam-calc) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-calc.zip) | android-java или flutter |
| Проект 5 | [Добавление, редактирование и удаление строк списка](https://github.com/R1GO0/pm01-practice/tree/exam-list) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-list.zip) | android-java или flutter |


## Системное программирование

| № | Задание | Архив | Что открыть |
| --- | --- | --- | --- |
| 1 | [Время работы Windows, память, диск и сведения о системе](https://github.com/R1GO0/pm01-practice/tree/exam-system) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-system.zip) | Practice.sln |
| 2 | [Секундомер и диалоги MessageBox](https://github.com/R1GO0/pm01-practice/tree/exam-dialog) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-dialog.zip) | Practice.sln |
| 3 | [Строки, регистр, кавычки, слова и палиндром](https://github.com/R1GO0/pm01-practice/tree/exam-strings) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-strings.zip) | Practice.sln |
| 4 | [Массив через указатели и отклонение от среднего](https://github.com/R1GO0/pm01-practice/tree/exam-array) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-array.zip) | Practice.sln |
| 5 | [Дублирование дескрипторов файла](https://github.com/R1GO0/pm01-practice/tree/exam-handles) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-handles.zip) | Practice.sln |
| 6 | [CreateThread, событие, критическая секция и барьер](https://github.com/R1GO0/pm01-practice/tree/exam-threads) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-threads.zip) | Practice.sln |
| 7 | [Производитель и потребитель, семафоры](https://github.com/R1GO0/pm01-practice/tree/exam-queue) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-queue.zip) | Practice.sln |
| 8 | [Банковские операции и синхронизация потоков](https://github.com/R1GO0/pm01-practice/tree/exam-bank) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-bank.zip) | Practice.sln |
| 9 | [Обедающие философы и блокировки](https://github.com/R1GO0/pm01-practice/tree/exam-philosophers) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-philosophers.zip) | Practice.sln |
| 10 | [Параллельное вычисление интеграла](https://github.com/R1GO0/pm01-practice/tree/exam-integral) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-integral.zip) | Practice.sln |
| 11 | [Параллельная сумма элементов массива](https://github.com/R1GO0/pm01-practice/tree/exam-sum) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-sum.zip) | Practice.sln |
| 12 | [Конвейер из трёх потоков для обработки файла](https://github.com/R1GO0/pm01-practice/tree/exam-pipeline) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-pipeline.zip) | Practice.sln |
| 13 | [Именованный канал и обмен запросом и ответом](https://github.com/R1GO0/pm01-practice/tree/exam-named) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-named.zip) | Practice.sln |
| 14 | [Локальный почтовый ящик и журнал сообщений](https://github.com/R1GO0/pm01-practice/tree/exam-mailslot) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-mailslot.zip) | Practice.sln |
| 15 | [Передача массива через канал и сортировка](https://github.com/R1GO0/pm01-practice/tree/exam-sort) | [Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/exam-sort.zip) | Practice.sln |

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

## Оформление практикума

Для блок-схемы ориентиром служит [ГОСТ 19.701-90](https://protect.gost.ru/gost/details/0c85e066-f89e-433d-a6d3-b7f746bd0c7c). Для диаграмм моделей используется [UML 2.5.1](https://www.omg.org/spec/UML/2.5.1/About-UML). [ГОСТ 19.202-78](https://protect.gost.ru/gost/details/39373bf1-70a6-45f5-921e-790a58325275) касается программного документа «Спецификация», а [ГОСТ 19.301-79](https://protect.gost.ru/gost/details/b25e0645-091a-425b-8558-3e0c3ce37315) — программы и методики испытаний. В этом практикуме для функции и таблицы протокола принят формат преподавателя. Полный комплект ЕСПД здесь не заявлен.

[Практикум с приложениями](docs/PM01.pdf) · [23 дополнительных задания](exam/Practice.pdf) · [Три редактируемые диаграммы UML](docs/UML.vsdx)

В основном PDF разборы занимают страницы 1–15. Со страницы 16 идут схемы и листы испытаний. В отдельных папках файл TESTS.md можно заполнить после выполнения. Для UML, C++ и Flutter доступны [проверка моделей](docs/tests-09-12.md), [поиск файла](docs/tests-cpp.md) и [проверка Flutter](docs/tests-flutter.md).
