# 29–32 · Логарифм рядом и протокол испытаний

**[Разбор кода по строкам и вопросы на защите](DEFENSE.md)**

[Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-29-32.zip) · [Разбор в PDF](29-32.pdf) · [Читать разбор](guide.md) · [Все задания](https://github.com/R1GO0/pm01-practice)

Распакуй архив целиком. Открой [Logarithm.sln](Logarithm.sln) в Visual Studio и нажми F5 или запусти [start.cmd](start.cmd). Нужны Windows и .NET 8 SDK с поддержкой Windows Forms.

Основной код — [LogSeries.cs](LogSeries.cs). Окно и обработчик кнопки — [Form1.cs](Form1.cs).

При x = 1,7 попробуй epsilon = 0,001 и epsilon = 0,000001. Получится 15 и 32 слагаемых соответственно. На второй странице PDF приведён протокол. Для самопроверки выполни `dotnet run -- --check`.
