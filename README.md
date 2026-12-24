# 25–28 · Кусочная функция и MSTest

**[Разбор кода по строкам и вопросы на защите](DEFENSE.md)**

[Скачать ZIP](https://github.com/R1GO0/pm01-practice/archive/refs/heads/task-25-28.zip) · [Разбор в PDF](25-28.pdf) · [Читать разбор](guide.md) · [Все задания](https://github.com/R1GO0/pm01-practice)

Распакуй архив целиком. Открой [Piecewise.sln](Piecewise.sln) в Visual Studio и нажми F5 или запусти [start.cmd](start.cmd). Нужны Windows и .NET 8 SDK с поддержкой Windows Forms.

Основной код — [Function.cs](Tasks/Function.cs). Окно и обработчик кнопки — [Form1.cs](Desktop/Form1.cs).

В Visual Studio выбери **Desktop** запускаемым проектом. Попробуй −1,5, 0, 5 и 10,001. Чтобы запустить 12 проверок, открой «Тест → Обозреватель тестов» или выполни `dotnet test Tests`. Тестам нужен кэш NuGet или интернет при первом восстановлении. Форма запускается отдельно через start.cmd без пакетов MSTest.
