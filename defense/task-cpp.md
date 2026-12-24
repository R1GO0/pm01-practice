# МДК 01.04 · Поиск файла на C++ · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 1–18

~~~text
  1  #define NOMINMAX
  2  #include <windows.h>
  3  #include <algorithm>
  4  #include <iostream>
  5  #include <string>
  6  #include <vector>
  8  // Для файла может быть установлено несколько флагов сразу.
  9  std::wstring attributes(DWORD flags) {
 10      std::vector<std::wstring> values;
 11      if (flags & FILE_ATTRIBUTE_READONLY) values.push_back(L"только чтение");
 12      if (flags & FILE_ATTRIBUTE_HIDDEN) values.push_back(L"скрытый");
 13      if (flags & FILE_ATTRIBUTE_SYSTEM) values.push_back(L"системный");
 14      if (flags & FILE_ATTRIBUTE_ARCHIVE) values.push_back(L"архивный");
 15      if (flags & FILE_ATTRIBUTE_COMPRESSED) values.push_back(L"сжатый");
 16      if (flags & FILE_ATTRIBUTE_ENCRYPTED) values.push_back(L"зашифрованный");
 17      if (flags & FILE_ATTRIBUTE_TEMPORARY) values.push_back(L"временный");
 18      if (flags & FILE_ATTRIBUTE_NORMAL) values.push_back(L"обычный");
~~~

NOMINMAX защищает std::max от макросов Windows. DWORD с атрибутами является набором битов. & проверяет один бит, отдельные if позволяют одновременно обнаружить несколько признаков.

### Строки 19–26

~~~text
 19      std::wstring result;
 20      for (const auto& value : values) {
 21          if (!result.empty()) result += L", ";
 22          result += value;
 24      return result.empty() ? L"код " + std::to_wstring(flags) : result;
~~~

Вектор содержит найденные подписи. const auto& обходит их без копирования. Разделитель добавляется только перед следующей подписью. Для неизвестных флагов сохраняется числовой код.

### Строки 27–39

~~~text
 27  void printLine(HANDLE out, const std::wstring& line) {
 28      DWORD written;
 29      DWORD mode;
 30      if (GetConsoleMode(out, &mode)) {
 31          WriteConsoleW(out, line.c_str(), static_cast<DWORD>(line.size()), &written, nullptr);
 32      } else {
 33          const int n = WideCharToMultiByte(CP_UTF8, 0, line.c_str(), -1, nullptr, 0, nullptr, nullptr);
 34          std::string bytes(n, '\0');
 35          WideCharToMultiByte(CP_UTF8, 0, line.c_str(), -1, bytes.data(), n, nullptr, nullptr);
 36          std::cout << bytes.c_str();
~~~

GetConsoleMode отличает консоль от перенаправленного вывода. Консоль принимает широкие символы через WriteConsoleW. Для перенаправления первый WideCharToMultiByte узнаёт размер, второй заполняет выделенную строку UTF-8.

### Строки 40–49

~~~text
 40  int main() {
 41      HANDLE out = GetStdHandle(STD_OUTPUT_HANDLE);
 42      printLine(out, L"Имя файла в текущей папке: ");
 43      char filename[80]{};
 44      HANDLE in = GetStdHandle(STD_INPUT_HANDLE);
 45      DWORD mode;
 46      if (GetConsoleMode(in, &mode)) {
 47          // Читаем кириллицу через Unicode, не меняя кодовую страницу консоли.
 48          wchar_t buffer[82]{};
 49          DWORD length = 0;
~~~

Ввод в консоли читается как UTF-16, иначе предполагается поток UTF-8. Массив из 80 байт включает нулевой терминатор. Для кириллицы 79 байт не равны 79 буквам.

### Строки 50–62

~~~text
 50          if (ReadConsoleW(in, buffer, 81, &length, nullptr)) {
 51              std::wstring line(buffer, length);
 52              line = line.substr(0, line.find_first_of(L"\r\n"));
 53              if (!WideCharToMultiByte(CP_UTF8, 0, line.c_str(), -1, filename, 80, nullptr, nullptr))
 54                  filename[0] = 0;
 56      } else if (!std::cin.getline(filename, sizeof filename)) {
 57          filename[0] = 0;
 59      if (!filename[0]) {
 60          printLine(out, L"Нужно от 1 до 79 байт UTF-8.\n");
 61          return 2;
~~~

Удаляются CR и LF. Преобразование с длиной −1 включает нулевой терминатор. Если буфера недостаточно, первый байт обнуляется, неполное имя не передаётся поиску.

### Строки 63–68

~~~text
 63      wchar_t name[80]{};
 64      if (!MultiByteToWideChar(CP_UTF8, MB_ERR_INVALID_CHARS, filename, -1, name, 80)
 65          || std::wstring(name).find_first_of(L"\\/:*?") != std::wstring::npos) {
 66          printLine(out, L"Введите только имя файла без пути и маски.\n");
 67          return 2;
~~~

Строгий перевод UTF-8 отклоняет ошибочные последовательности. find_first_of ищет любой запрещённый символ пути или маски, npos означает отсутствие совпадений.

### Строки 69–74

~~~text
 69      WIN32_FILE_ATTRIBUTE_DATA data{};
 70      if (!GetFileAttributesExW(name, GetFileExInfoStandard, &data)
 71          || (data.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY)) {
 72          printLine(out, L"File not found!\n");
 73          return 1;
~~~

GetFileAttributesExW заполняет метаданные без чтения содержимого. DIRECTORY отдельно исключает папки. Пример объединяет ошибки доступа и отсутствие файла в одно сообщение.

### Строки 75–79

~~~text
 75      ULARGE_INTEGER size{};
 76      size.HighPart = data.nFileSizeHigh;
 77      size.LowPart = data.nFileSizeLow;
 78      std::wstring lines[] = { L"Размер: " + std::to_wstring(size.QuadPart) + L" байт",
 79                               L"Атрибуты: " + attributes(data.dwFileAttributes) };
~~~

Старшая и младшая половины размера объединяются в ULARGE_INTEGER. При HighPart = 1 и LowPart = 5 размер равен 4294967301 байту. Одно младшее поле показало бы только 5.

### Строки 80–94

~~~text
 80      CONSOLE_SCREEN_BUFFER_INFO info{};
 81      const bool console = GetConsoleScreenBufferInfo(out, &info) != 0;
 82      const auto& w = info.srWindow;
 83      if (console) SetConsoleTextAttribute(out, FOREGROUND_GREEN | FOREGROUND_INTENSITY);
 84      int y = (w.Top + w.Bottom) / 2;
 85      for (const auto& line : lines) {
 86          if (console) {
 87              int dx = (w.Right - w.Left + 1 - static_cast<int>(line.size())) / 2;
 88              SetConsoleCursorPosition(out, {static_cast<SHORT>(w.Left + std::max(0, dx)), static_cast<SHORT>(y++)});
 90          printLine(out, line + L"\n");
 92      if (console) SetConsoleTextAttribute(out, info.wAttributes);
 93      return 0;
~~~

Используются координаты видимой части консоли. +1 учитывает включённые границы. max ограничивает отрицательный отступ. y++ передаёт текущую строку и сдвигает следующую. Исходный цвет восстанавливается после вывода.

## Самопроверка

**Почему нельзя проверять flags == HIDDEN?**

У скрытого файла одновременно может стоять архивный бит. Равенство всего числа тогда ложно, хотя нужный бит установлен.
