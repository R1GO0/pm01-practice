# ПМ.01 · 23 задания с решениями

[Открыть схемы и протоколы испытаний](Practice.pdf)

**[Разбор всех 23 заданий по строкам](DEFENSE.md)**

В каждом задании есть исходники, объяснение алгоритма и контрольный пример в README.md. Распакуй ZIP целиком в короткую папку, например C:\Study. Нумерация системных примеров нужна для навигации и не обозначает номера билетов.

- **C#** — открой Guess.sln в Visual Studio с .NET 8 и нажми F5. Для запуска из папки есть start.cmd.
- **Мобильная разработка** — выбери одну папку. Для задания с ListView и EditText открой android-java в Android Studio. Для Flutter открой flutter и выполни команды «flutter pub get» и «flutter run -d windows». Для запуска на Android выбери подключённое устройство. Первая сборка может потребовать интернет. В методичках используется Java и XML. Уточни у преподавателя, принимается ли Flutter.
- **C++** — открой Practice.sln в Visual Studio 2022 с компонентами C++ и Windows SDK. Запуск без отладки — Ctrl+F5. Оставь input.txt рядом с проектом, если он есть в архиве.

## Пример билета

Эти три задания составляют один пример билета. Конвертер должен показать 18, 7.2 и 25.2 км/ч при вводе 5, 2 и 7 м/с. В задаче с каналом файл передают два процесса, а родитель получает одно уведомление на локальный почтовый ящик. Так в решении ограничена рассылка.

| МДК | Задание | Папка | Что открыть |
| --- | --- | --- | --- |
| 01.01 и 01.02 | [«Угадай число» за две минуты, модальные настройки](guess/README.md) | [guess](guess/) | Guess.sln |
| 01.03 | [Скорость из м/с в км/ч, история и очистка](speed/README.md) | [speed](speed/) | android-java или flutter |
| 01.04 | [Передача файла между двумя дочерними процессами](pipe/README.md) | [pipe](pipe/) | Practice.sln |


## Пять мобильных проектов

| № | Задание | Папка | Что открыть |
| --- | --- | --- | --- |
| Проект 1 | [Четыре кнопки и общий обработчик нажатия](buttons/README.md) | [buttons](buttons/) | android-java или flutter |
| Проект 2 | [Добавление звёздочек и копирование текста](copy/README.md) | [copy](copy/) | android-java или flutter |
| Проект 3 | [Изменение цветов текста и фона](colors/README.md) | [colors](colors/) | android-java или flutter |
| Проект 4 | [Калькулятор, проверка ввода и отладка](calc/README.md) | [calc](calc/) | android-java или flutter |
| Проект 5 | [Добавление, редактирование и удаление строк списка](list/README.md) | [list](list/) | android-java или flutter |


## Системное программирование

| № | Задание | Папка | Что открыть |
| --- | --- | --- | --- |
| 1 | [Время работы Windows, память, диск и сведения о системе](system/README.md) | [system](system/) | Practice.sln |
| 2 | [Секундомер и диалоги MessageBox](dialog/README.md) | [dialog](dialog/) | Practice.sln |
| 3 | [Строки, регистр, кавычки, слова и палиндром](strings/README.md) | [strings](strings/) | Practice.sln |
| 4 | [Массив через указатели и отклонение от среднего](array/README.md) | [array](array/) | Practice.sln |
| 5 | [Дублирование дескрипторов файла](handles/README.md) | [handles](handles/) | Practice.sln |
| 6 | [CreateThread, событие, критическая секция и барьер](threads/README.md) | [threads](threads/) | Practice.sln |
| 7 | [Производитель и потребитель, семафоры](queue/README.md) | [queue](queue/) | Practice.sln |
| 8 | [Банковские операции и синхронизация потоков](bank/README.md) | [bank](bank/) | Practice.sln |
| 9 | [Обедающие философы и блокировки](philosophers/README.md) | [philosophers](philosophers/) | Practice.sln |
| 10 | [Параллельное вычисление интеграла](integral/README.md) | [integral](integral/) | Practice.sln |
| 11 | [Параллельная сумма элементов массива](sum/README.md) | [sum](sum/) | Practice.sln |
| 12 | [Конвейер из трёх потоков для обработки файла](pipeline/README.md) | [pipeline](pipeline/) | Practice.sln |
| 13 | [Именованный канал и обмен запросом и ответом](named/README.md) | [named](named/) | Practice.sln |
| 14 | [Локальный почтовый ящик и журнал сообщений](mailslot/README.md) | [mailslot](mailslot/) | Practice.sln |
| 15 | [Передача массива через канал и сортировка](sort/README.md) | [sort](sort/) | Practice.sln |

## Оформление практикума

Для блок-схемы ориентиром служит [ГОСТ 19.701-90](https://protect.gost.ru/gost/details/0c85e066-f89e-433d-a6d3-b7f746bd0c7c). Для диаграмм моделей используется [UML 2.5.1](https://www.omg.org/spec/UML/2.5.1/About-UML). [ГОСТ 19.202-78](https://protect.gost.ru/gost/details/39373bf1-70a6-45f5-921e-790a58325275) касается программного документа «Спецификация», а [ГОСТ 19.301-79](https://protect.gost.ru/gost/details/b25e0645-091a-425b-8558-3e0c3ce37315) — программы и методики испытаний. В этом практикуме для функции и таблицы протокола принят формат преподавателя. Полный комплект ЕСПД здесь не заявлен.

[Все 23 схемы и методики одним файлом](Practice.pdf)

| Задание | Схема и проверка | Таблица |
| --- | --- | --- |
| [Массив через указатели](array/README.md) | [PDF](array/Practice.pdf) | [Протокол](array/TESTS.md) |
| [Банковские операции нескольких потоков](bank/README.md) | [PDF](bank/Practice.pdf) | [Протокол](bank/TESTS.md) |
| [Четыре кнопки](buttons/README.md) | [PDF](buttons/Practice.pdf) | [Протокол](buttons/TESTS.md) |
| [Калькулятор](calc/README.md) | [PDF](calc/Practice.pdf) | [Протокол](calc/TESTS.md) |
| [Цвета текста и фона](colors/README.md) | [PDF](colors/Practice.pdf) | [Протокол](colors/TESTS.md) |
| [Звёздочки и копирование](copy/README.md) | [PDF](copy/Practice.pdf) | [Протокол](copy/TESTS.md) |
| [Диалоги и секундомер](dialog/README.md) | [PDF](dialog/Practice.pdf) | [Протокол](dialog/TESTS.md) |
| [Угадай число](guess/README.md) | [PDF](guess/Practice.pdf) | [Протокол](guess/TESTS.md) |
| [Дублирование дескрипторов](handles/README.md) | [PDF](handles/Practice.pdf) | [Протокол](handles/TESTS.md) |
| [Параллельное вычисление интеграла](integral/README.md) | [PDF](integral/Practice.pdf) | [Протокол](integral/TESTS.md) |
| [Редактор списка](list/README.md) | [PDF](list/Practice.pdf) | [Протокол](list/TESTS.md) |
| [Почтовый ящик и журнал](mailslot/README.md) | [PDF](mailslot/Practice.pdf) | [Протокол](mailslot/TESTS.md) |
| [Именованный канал Windows](named/README.md) | [PDF](named/Practice.pdf) | [Протокол](named/TESTS.md) |
| [Обедающие философы](philosophers/README.md) | [PDF](philosophers/Practice.pdf) | [Протокол](philosophers/TESTS.md) |
| [Передача файла между процессами](pipe/README.md) | [PDF](pipe/Practice.pdf) | [Протокол](pipe/TESTS.md) |
| [Конвейер обработки файла](pipeline/README.md) | [PDF](pipeline/Practice.pdf) | [Протокол](pipeline/TESTS.md) |
| [Производитель и потребитель](queue/README.md) | [PDF](queue/Practice.pdf) | [Протокол](queue/TESTS.md) |
| [Передача и сортировка массива](sort/README.md) | [PDF](sort/Practice.pdf) | [Протокол](sort/TESTS.md) |
| [Перевод скорости](speed/README.md) | [PDF](speed/Practice.pdf) | [Протокол](speed/TESTS.md) |
| [Строки, регистр и палиндром](strings/README.md) | [PDF](strings/Practice.pdf) | [Протокол](strings/TESTS.md) |
| [Параллельная сумма массива](sum/README.md) | [PDF](sum/Practice.pdf) | [Протокол](sum/TESTS.md) |
| [Системная информация](system/README.md) | [PDF](system/Practice.pdf) | [Протокол](system/TESTS.md) |
| [Потоки, событие, критическая секция и барьер](threads/README.md) | [PDF](threads/Practice.pdf) | [Протокол](threads/TESTS.md) |
