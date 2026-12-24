# Передача файла между процессами · МДК 01.04 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 1–11

~~~text
  1  #define NOMINMAX
  2  #include <windows.h>
  3  #include <iostream>
  4  #include <string>
  5  #include <cstdint>
  6  #include <stdexcept>
  7  #include <fstream>
  8  #include <algorithm>
  9  #include <iterator>
 11  // Каждый дескриптор закрывается один раз, в том числе при исключениях.
~~~

NOMINMAX не даёт заголовкам Windows подменить имена min и max макросами. В коде ниже обычные типы C++ соседствуют с HANDLE — значением для обращения к объекту Windows в таблице конкретного процесса.

### Строки 12–16

~~~text
 12  struct Handle {
 13      HANDLE value;
 14      explicit Handle(HANDLE h = nullptr) : value(h) {}
 15      Handle(const Handle&) = delete;
 16      Handle& operator=(const Handle&) = delete;
~~~

Handle связывает срок жизни объекта C++ и открытого ресурса. explicit защищает от случайного неявного преобразования. Список инициализации сразу задаёт value. Удалённые конструктор копирования и присваивание исключают два независимых владельца одного дескриптора.

### Строки 17–23

~~~text
 17      ~Handle() { close(); }
 18      void close() {
 19          if (value && value != INVALID_HANDLE_VALUE) CloseHandle(value);
 20          value = nullptr;
~~~

Деструктор вызывает close даже при выходе через исключение. Проверяются и nullptr, и INVALID_HANDLE_VALUE, потому что разные функции сигнализируют об ошибке по-разному. Обнуление делает повторный close безопасным.

### Строки 24–30

~~~text
 24  void require(bool ok, const char* operation) {
 25      if (!ok) {
 26          DWORD code = GetLastError();
 27          throw std::runtime_error(std::string(operation) + " failed, Win32 error " + std::to_string(code));
~~~

require получает результат операции и её имя. GetLastError читается сразу после неудачи, пока его не изменил другой вызов. runtime_error переносит информацию вверх. При логической ошибке без сбоя WinAPI последний код может оказаться старым.

### Строки 31–34

~~~text
 31  // ReadFile и WriteFile работают с байтами, в том числе с нулевыми.
 32  unsigned long long transfer(HANDLE from, HANDLE to, bool readingPipe) {
 33      char buffer[4096];
 34      unsigned long long total = 0;
~~~

Один алгоритм для обоих направлений. У отправителя from — файл, to — канал. У получателя наоборот. Буфер 4096 ограничивает только порцию, счётчик накапливает объём всех порций. Бинарные нули тоже данные.

### Строки 35–41

~~~text
 35      for (;;) {
 36          DWORD count = 0;
 37          if (!ReadFile(from, buffer, sizeof buffer, &count, nullptr)) {
 38              if (readingPipe && GetLastError() == ERROR_BROKEN_PIPE) break;
 39              require(false, "ReadFile");
 41          if (!count) break;
~~~

&count даёт системе адрес, куда записать фактическое количество прочитанных байтов. nullptr в последнем параметре соответствует синхронному режиму. Ошибка ERROR_BROKEN_PIPE ожидаема только при чтении канала после закрытия писателя. Обычный конец файла даёт ноль байтов.

### Строки 42–48

~~~text
 42          DWORD offset = 0;
 43          while (offset < count) {
 44              DWORD sent = 0;
 45              require(WriteFile(to, buffer + offset, count - offset, &sent, nullptr) && sent, "WriteFile");
 46              offset += sent;
 48          total += count;
~~~

WriteFile может записать часть порции. Если из 100 принято 60, следующая запись начинается в buffer + 60 и просит 40. Проверка sent не даёт бесконечно повторять запись без продвижения. Смещение обнуляется для каждой новой порции.

### Строки 49–52

~~~text
 50      return total;
~~~

total увеличивается один раз на всю порцию, после завершения всех дозаписей. Для файла 4097 байт возможны чтения 4096 и 1. В канале границы чтений могут отличаться, важна последовательность байтов.

### Строки 53–61

~~~text
 53  void writer(HANDLE pipe) {
 54      Handle out(pipe);
 55      Handle file(CreateFileW(L"input.txt", GENERIC_READ, FILE_SHARE_READ, nullptr,
 56                              OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr));
 57      require(file.value != INVALID_HANDLE_VALUE, "Open input.txt");
 58      auto bytes = transfer(file.value, out.value, false);
 59      std::cout << "Writer sent " << bytes << " bytes\n";
~~~

writer называется по действию с каналом. OPEN_EXISTING требует существования input.txt. GENERIC_READ даёт чтение, FILE_SHARE_READ допускает других читателей. При выходе из функции закроется и конец записи.

### Строки 62–68

~~~text
 62  void reader(HANDLE pipe, const wchar_t* name) {
 63      Handle in(pipe);
 64      Handle file(CreateFileW(L"copy.bin", GENERIC_WRITE, 0, nullptr,
 65                              CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr));
 66      require(file.value != INVALID_HANDLE_VALUE, "Create copy.bin");
 67      auto bytes = transfer(in.value, file.value, true);
 68      file.close();
~~~

reader создаёт copy.bin заново, CREATE_ALWAYS перезапишет старый файл. Флаг true разрешает считать обрыв после закрытия писателя концом потока. Явное закрытие файла завершает работу с ним до уведомления.

### Строки 69–77

~~~text
 69      // Только один локальный адрес и одно уведомление за передачу.
 70      Handle slot(CreateFileW(name, GENERIC_WRITE, FILE_SHARE_READ, nullptr,
 71                              OPEN_EXISTING, 0, nullptr));
 72      require(slot.value != INVALID_HANDLE_VALUE, "Open local mailslot");
 73      DWORD sent = 0;
 74      require(WriteFile(slot.value, &bytes, sizeof bytes, &sent, nullptr)
 75              && sent == sizeof bytes, "Write status");
~~~

Получатель открывает созданный родителем ящик на запись. Передаётся адрес переменной bytes и её размер, а не адрес файла. В этой сборке отправляются восемь байтов числа, даже для пустого файла. Проверка sent подтверждает размер сообщения.

### Строки 78–81

~~~text
 78  void start(Handle& child, const std::wstring& role, HANDLE end, const std::wstring& slot) {
 79      wchar_t exe[32768]{};
 80      DWORD size = GetModuleFileNameW(nullptr, exe, 32768);
 81      require(size && size < 32768, "GetModuleFileName");
~~~

Ссылка Handle& позволяет записать результат в объект родителя. GetModuleFileNameW с nullptr получает путь текущего EXE. Проверка длины исключает пустой и обрезанный путь. Кавычки защищают пробелы в пути.

### Строки 82–83

~~~text
 82      std::wstring args = L"\"" + std::wstring(exe) + L"\" " + role + L" " +
 83          std::to_wstring(reinterpret_cast<uintptr_t>(end)) + L" " + slot;
~~~

В командную строку входят роль, числовое значение дескриптора и адрес ящика. uintptr_t достаточно широк для представления указателя. Одна передача числа прав на объект не даёт. Нужен также механизм наследования.

### Строки 84–88

~~~text
 84      STARTUPINFOW info{};
 85      info.cb = sizeof info;
 86      PROCESS_INFORMATION process{};
 87      // Второй конец остаётся ненаследуемым. Родитель запускает детей по очереди,
 88      // но ждёт их только после запуска обоих.
~~~

{} обнуляет поля структур. cb сообщает Windows размер STARTUPINFO. PROCESS_INFORMATION получит дескрипторы процесса и первичного потока. Они разные, у каждого свой срок жизни.

### Строки 89–91

~~~text
 89      require(SetHandleInformation(end, HANDLE_FLAG_INHERIT, HANDLE_FLAG_INHERIT), "Enable inheritance");
 90      BOOL ok = CreateProcessW(exe, args.data(), nullptr, nullptr, TRUE, 0,
 91                               nullptr, nullptr, &info, &process);
~~~

Маска HANDLE_FLAG_INHERIT определяет изменяемый бит, третий аргумент устанавливает его. TRUE разрешает CreateProcess наследование наследуемых дескрипторов. args.data() в C++17 даёт изменяемый буфер. Важно, что второй конец канала в этот момент не наследуется.

### Строки 92–97

~~~text
 92      DWORD code = GetLastError();
 93      if (ok) { child.value = process.hProcess; CloseHandle(process.hThread); }
 94      require(SetHandleInformation(end, HANDLE_FLAG_INHERIT, 0), "Disable inheritance");
 95      if (!ok) { SetLastError(code); require(false, "CreateProcess"); }
~~~

Дескриптор процесса оставляем для ожидания, первичного потока закрываем сразу. CloseHandle не останавливает сам поток. Флаг наследования снимаем. Сохранённый код ошибки восстанавливаем, чтобы require сообщил причину именно сбоя запуска.

### Строки 98–103

~~~text
 98  bool equalFiles() {
 99      std::ifstream src("input.txt", std::ios::binary), dst("copy.bin", std::ios::binary);
100      using It = std::istreambuf_iterator<char>;
101      return src && dst && std::equal(It(src), It(), It(dst), It());
~~~

В бинарном режиме нет преобразования переводов строки. It(src) начинает чтение, It() означает конец. Четыре итератора сравнивают и содержимое, и длины. Одного равенства числа байтов для доказательства совпадения недостаточно.

### Строки 104–108

~~~text
104  void parent() {
105      // Уникальное имя исключает попадание сообщения в соседний запуск.
106      const std::wstring slotName = L"\\\\.\\mailslot\\PM01_" + std::to_wstring(GetCurrentProcessId());
107      Handle slot(CreateMailslotW(slotName.c_str(), 8, 3000, nullptr));
108      require(slot.value != INVALID_HANDLE_VALUE, "CreateMailslot");
~~~

В имени ящика точка означает этот компьютер, PID разделяет одновременные запуски. 8 ограничивает размер одного сообщения в байтах, 3000 — ожидание чтения в миллисекундах. Сама граница рассылки обеспечивается адресом и одним вызовом записи. Имена файлов всё равно общие для одной папки.

### Строки 109–111

~~~text
109      Handle in, out, consumer, producer;
110      require(CreatePipe(&in.value, &out.value, nullptr, 0), "CreatePipe");
111      try {
~~~

CreatePipe через два адреса возвращает сначала конец чтения, затем записи. nullptr даёт исходно ненаследуемые дескрипторы. Ноль оставляет системе выбор размера буфера.

### Строки 112–115

~~~text
112          start(consumer, L"read", in.value, slotName);
113          in.close();
114          start(producer, L"write", out.value, slotName);
115          out.close(); // Иначе читатель не увидит конец потока.
~~~

Сначала запускается потребитель. Он может ждать данные, пока родитель запускает производителя. Свои копии родитель закрывает. Если оставить out открытым, получатель продолжит ждать данные, а родитель будет ждать получателя.

### Строки 116–121

~~~text
116      } catch (...) {
117          in.close(); out.close();
118          if (consumer.value) WaitForSingleObject(consumer.value, 3000);
119          if (producer.value) WaitForSingleObject(producer.value, 3000);
120          throw;
~~~

Если второй запуск сорвался, закрытие концов разблокирует уже запущенного ребёнка. Ожидание ограничено тремя секундами для каждого существующего процесса. throw без аргумента повторно передаёт исходное исключение.

### Строки 122–128

~~~text
122      HANDLE children[] = {consumer.value, producer.value};
123      require(WaitForMultipleObjects(2, children, TRUE, INFINITE) == WAIT_OBJECT_0, "Wait for children");
124      for (HANDLE child : children) {
125          DWORD result = 0;
126          require(GetExitCodeProcess(child, &result), "GetExitCodeProcess");
127          if (result) throw std::runtime_error("Child process failed. Check input.txt and output permissions.");
~~~

TRUE требует завершения обоих, INFINITE не задаёт тайм-аут. Успех ожидания не доказывает успех копирования. GetExitCodeProcess возвращает признак получения кода, сам код попадает в result. Ненулевой код ребёнка считается ошибкой.

### Строки 129–135

~~~text
129      unsigned long long bytes = 0;
130      DWORD got = 0;
131      require(ReadFile(slot.value, &bytes, sizeof bytes, &got, nullptr) && got == sizeof bytes, "Read status");
132      if (!equalFiles()) throw std::runtime_error("Files differ");
133      std::cout << "Mailslot: " << bytes << " bytes. input.txt == copy.bin. OK\n";
~~~

Проверяются длина сообщения и содержимое файлов. Само значение bytes здесь только сообщается, отдельно с длиной файла оно не сравнивается. При ошибке копирования родитель не должен печатать успешный итог.

### Строки 136–143

~~~text
136  int wmain(int argc, wchar_t** argv) {
137      try {
138          if (argc == 1) parent();
139          else if (argc == 4) {
140              HANDLE end = reinterpret_cast<HANDLE>(static_cast<uintptr_t>(std::stoull(argv[2])));
141              if (std::wstring(argv[1]) == L"read") reader(end, argv[3]);
142              else if (std::wstring(argv[1]) == L"write") writer(end);
143              else return 2;
~~~

wmain получает широкие строки. При argc = 1 есть только имя программы. При argc = 4 добавляются роль, дескриптор и имя ящика. stoull читает число, затем выполняется обратное преобразование к HANDLE. Роль выбирает функцию, поэтому дети не создают новую пару процессов.

### Строки 144–150

~~~text
144          } else return 2;
145          return 0;
146      } catch (const std::exception& e) {
147          std::cerr << e.what() << '\n';
148          return 1;
~~~

Код 2 сообщает неверный режим запуска. При обычном завершении возвращается 0. Исключения ловятся по константной ссылке без копирования и приводят к коду 1, который увидит родитель.

## Самопроверка

**Как объяснить программу за полминуты?**

Родитель создаёт канал и локальный ящик, запускает две копии программы с разными ролями. Один ребёнок читает файл и пишет в канал, другой читает канал и создаёт копию. Родитель закрывает лишние дескрипторы, ждёт обоих, проверяет коды, сообщение и файлы.

**Почему не дождаться первого сразу после start?**

Первый ждёт данные от второго. Если родитель в это время ждёт первого, до запуска второго дело никогда не дойдёт. При обратном порядке большой файл мог бы заполнить буфер до появления читателя.

**Что значит ограничить рассылку?**

В условии нет числа адресатов или частоты. В этой реализации уведомление одно, оно адресовано конкретному локальному ящику. Данные файла через него не идут. Это не сетевой ограничитель частоты.
