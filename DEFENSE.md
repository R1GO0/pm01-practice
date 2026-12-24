# Системная информация · C++17 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 7–11

~~~text
  7  #pragma comment(lib, "Advapi32.lib")
  9  int main() {
 10      _setmode(_fileno(stdout), _O_U16TEXT);
 11      auto seconds = GetTickCount64() / 1000;
~~~

Директива подключает библиотеку для GetUserNameW. _O_U16TEXT подготавливает широкий вывод. GetTickCount64 измеряет миллисекунды с запуска системы, деление на 1000 отбрасывает доли секунды.

### Строки 12–15

~~~text
 12      SYSTEMTIME local{};
 13      GetLocalTime(&local);
 14      wchar_t host[MAX_COMPUTERNAME_LENGTH+1]{}, user[UNLEN+1]{};
 15      DWORD hn = MAX_COMPUTERNAME_LENGTH+1, un = UNLEN+1;
~~~

GetLocalTime заполняет структуру календарного времени по адресу. Для имён создаются широкие буферы с дополнительным местом под завершающий ноль. В hn и un сначала передаётся доступная ёмкость.

### Строки 16–18

~~~text
 16      MEMORYSTATUSEX ram{};
 17      ram.dwLength = sizeof ram;
 18      ULARGE_INTEGER available{};
~~~

Обнуление структуры само не устанавливает dwLength. Перед вызовом нужно записать её размер в байтах. ULARGE_INTEGER позволяет вместить объём диска, который легко превышает 32 бита.

### Строки 19–24

~~~text
 19      if (!GetComputerNameW(host, &hn) || !GetUserNameW(user, &un)
 20          || !GlobalMemoryStatusEx(&ram) || !GetDiskFreeSpaceExW(L".", &available, nullptr, nullptr)) {
 21          auto error = GetLastError();
 22          std::wcerr << L"Win32 error " << error << L"\n";
 23          return 1;
~~~

В цепочке || первая неудача останавливает дальнейшие вызовы. Поэтому GetLastError относится к ней. Точка задаёт текущую папку. Первое выходное значение функции диска — доступное данному пользователю пространство, оно может учитывать квоты.

### Строки 25–33

~~~text
 25      std::wcout << L"Компьютер: " << host << L"\nПользователь: " << user
 26          << L"\nВремя работы Windows: " << seconds/86400 << L" дн. "
 27          << seconds/3600%24 << L" ч. " << seconds/60%60 << L" мин. " << seconds%60 << L" с.\n"
 28          << std::setfill(L'0') << std::setw(2) << local.wDay << L"." << std::setw(2) << local.wMonth
 29          << L"." << local.wYear << L" " << std::setw(2) << local.wHour << L":" << std::setw(2)
 30          << local.wMinute << L":" << std::setw(2) << local.wSecond
 31          << L"\nДоступная ОЗУ, МиБ: " << ram.ullAvailPhys/(1024*1024)
 32          << L"\nДоступно на текущем диске, МиБ: " << available.QuadPart/(1024*1024) << L"\n";
~~~

Деление на 1024 × 1024 даёт полные МиБ. setw влияет на ближайшее поле, setfill сохраняет символ заполнения. Остатки от деления выделяют минуты и секунды из общего времени.

## Самопроверка

**Может ли смена часового пояса изменить показанное время работы?**

Она меняет местную дату и время, но счётчик миллисекунд после запуска не зависит от часового пояса.
