# Передача и сортировка массива · C++17 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 3–13

~~~text
  3  #include <iostream>
  4  #include <string>
  5  #include <cstdint>
  6  #include <stdexcept>
  7  #include <fstream>
  8  #include <algorithm>
  9  #include <iterator>
 10  #include <vector>
 11  #include <sstream>
 13  // Каждый дескриптор закрывается один раз, в том числе при исключениях.
~~~

NOMINMAX не даёт заголовкам Windows подменить имена min и max макросами. В коде ниже обычные типы C++ соседствуют с HANDLE — значением для обращения к объекту Windows в таблице конкретного процесса.

### Строки 14–18

~~~text
 14  struct Handle {
 15      HANDLE value;
 16      explicit Handle(HANDLE h = nullptr) : value(h) {}
 17      Handle(const Handle&) = delete;
 18      Handle& operator=(const Handle&) = delete;
~~~

Handle связывает срок жизни объекта C++ и открытого ресурса. explicit защищает от случайного неявного преобразования. Список инициализации сразу задаёт value. Удалённые конструктор копирования и присваивание исключают два независимых владельца одного дескриптора.

### Строки 19–25

~~~text
 19      ~Handle() { close(); }
 20      void close() {
 21          if (value && value != INVALID_HANDLE_VALUE) CloseHandle(value);
 22          value = nullptr;
~~~

Деструктор вызывает close даже при выходе через исключение. Проверяются и nullptr, и INVALID_HANDLE_VALUE, потому что разные функции сигнализируют об ошибке по-разному. Обнуление делает повторный close безопасным.

### Строки 26–32

~~~text
 26  void require(bool ok, const char* operation) {
 27      if (!ok) {
 28          DWORD code = GetLastError();
 29          throw std::runtime_error(std::string(operation) + " failed, Win32 error " + std::to_string(code));
~~~

require получает результат операции и её имя. GetLastError читается сразу после неудачи, пока его не изменил другой вызов. runtime_error переносит информацию вверх. При логической ошибке без сбоя WinAPI последний код может оказаться старым.

### Строки 33–36

~~~text
 33  // ReadFile и WriteFile работают с байтами, в том числе с нулевыми.
 34  unsigned long long transfer(HANDLE from, HANDLE to, bool readingPipe) {
 35      char buffer[4096];
 36      unsigned long long total = 0;
~~~

Один алгоритм для обоих направлений. У отправителя from — файл, to — канал. У получателя наоборот. Буфер 4096 ограничивает только порцию, счётчик накапливает объём всех порций. Бинарные нули тоже данные.

### Строки 37–43

~~~text
 37      for (;;) {
 38          DWORD count = 0;
 39          if (!ReadFile(from, buffer, sizeof buffer, &count, nullptr)) {
 40              if (readingPipe && GetLastError() == ERROR_BROKEN_PIPE) break;
 41              require(false, "ReadFile");
 43          if (!count) break;
~~~

&count даёт системе адрес, куда записать фактическое количество прочитанных байтов. nullptr в последнем параметре соответствует синхронному режиму. Ошибка ERROR_BROKEN_PIPE ожидаема только при чтении канала после закрытия писателя. Обычный конец файла даёт ноль байтов.

### Строки 44–50

~~~text
 44          DWORD offset = 0;
 45          while (offset < count) {
 46              DWORD sent = 0;
 47              require(WriteFile(to, buffer + offset, count - offset, &sent, nullptr) && sent, "WriteFile");
 48              offset += sent;
 50          total += count;
~~~

WriteFile может записать часть порции. Если из 100 принято 60, следующая запись начинается в buffer + 60 и просит 40. Проверка sent не даёт бесконечно повторять запись без продвижения. Смещение обнуляется для каждой новой порции.

### Строки 51–54

~~~text
 52      return total;
~~~

total увеличивается один раз на всю порцию, после завершения всех дозаписей. Для файла 4097 байт возможны чтения 4096 и 1. В канале границы чтений могут отличаться, важна последовательность байтов.

### Строки 55–63

~~~text
 55  void writer(HANDLE pipe) {
 56      Handle out(pipe);
 57      Handle file(CreateFileW(L"input.txt", GENERIC_READ, FILE_SHARE_READ, nullptr,
 58                              OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr));
 59      require(file.value != INVALID_HANDLE_VALUE, "Open input.txt");
 60      auto bytes = transfer(file.value, out.value, false);
 61      std::cout << "Writer sent " << bytes << " bytes\n";
~~~

writer называется по действию с каналом. OPEN_EXISTING требует существования input.txt. GENERIC_READ даёт чтение, FILE_SHARE_READ допускает других читателей. При выходе из функции закроется и конец записи.

### Строки 64–70

~~~text
 64  void reader(HANDLE pipe, const wchar_t* name) {
 65      Handle in(pipe);
 66      Handle file(CreateFileW(L"copy.bin", GENERIC_WRITE, 0, nullptr,
 67                              CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr));
 68      require(file.value != INVALID_HANDLE_VALUE, "Create copy.bin");
 69      auto bytes = transfer(in.value, file.value, true);
 70      file.close();
~~~

reader создаёт copy.bin заново, CREATE_ALWAYS перезапишет старый файл. Флаг true разрешает считать обрыв после закрытия писателя концом потока. Явное закрытие файла завершает работу с ним до уведомления.

### Строки 71–74

~~~text
 71      std::ifstream input("copy.bin");
 72      std::vector<int> numbers;
 73      std::string token;
 74      while (input >> token) {
~~~

После закрытия бинарной копии файл снова открывается как текст. >> token читает до пробела, табуляции или переноса. vector хранит числа, заранее знать их количество не требуется.

### Строки 75–79

~~~text
 75          size_t used = 0;
 76          int n = std::stoi(token, &used);
 77          if (used != token.size()) throw std::runtime_error("Expected integers");
 78          numbers.push_back(n);
~~~

stoi записывает в used число разобранных символов. Для 12abc вернулось бы 12 и used = 2. Сравнение с длиной 5 обнаружит хвост. Если цифр нет или значение вне int, stoi сам бросает исключение.

### Строки 80–81

~~~text
 80      if (input.bad() || numbers.empty()) throw std::runtime_error("No numbers");
 81      std::sort(numbers.begin(), numbers.end());
~~~

bad выявляет ошибку чтения, обычный конец файла допустим. empty отдельно отвергает отсутствие чисел. sort меняет вектор на месте в диапазоне от begin включительно до end исключительно. Повторяющиеся тройки остаются.

### Строки 82–86

~~~text
 82      std::ofstream sorted("sorted.txt");
 83      for (int n : numbers) sorted << n << " ";
 84      sorted << "\n";
 85      sorted.close();
 86      if (!sorted) throw std::runtime_error("Cannot write sorted.txt");
~~~

sorted.txt хранит упорядоченные значения. Закрытие перед проверкой позволяет заметить ошибку финальной записи. copy.bin остаётся исходной копией, иначе сравнение с оригиналом потеряло бы смысл.

### Строки 87–95

~~~text
 87      // Только один локальный адрес и одно уведомление за передачу.
 88      Handle slot(CreateFileW(name, GENERIC_WRITE, FILE_SHARE_READ, nullptr,
 89                              OPEN_EXISTING, 0, nullptr));
 90      require(slot.value != INVALID_HANDLE_VALUE, "Open local mailslot");
 91      DWORD sent = 0;
 92      require(WriteFile(slot.value, &bytes, sizeof bytes, &sent, nullptr)
 93              && sent == sizeof bytes, "Write status");
~~~

Получатель открывает созданный родителем ящик на запись. Передаётся адрес переменной bytes и её размер, а не адрес файла. В этой сборке отправляются восемь байтов числа, даже для пустого файла. Проверка sent подтверждает размер сообщения.

### Строки 96–99

~~~text
 96  void start(Handle& child, const std::wstring& role, HANDLE end, const std::wstring& slot) {
 97      wchar_t exe[32768]{};
 98      DWORD size = GetModuleFileNameW(nullptr, exe, 32768);
 99      require(size && size < 32768, "GetModuleFileName");
~~~

Ссылка Handle& позволяет записать результат в объект родителя. GetModuleFileNameW с nullptr получает путь текущего EXE. Проверка длины исключает пустой и обрезанный путь. Кавычки защищают пробелы в пути.

### Строки 100–101

~~~text
100      std::wstring args = L"\"" + std::wstring(exe) + L"\" " + role + L" " +
101          std::to_wstring(reinterpret_cast<uintptr_t>(end)) + L" " + slot;
~~~

В командную строку входят роль, числовое значение дескриптора и адрес ящика. uintptr_t достаточно широк для представления указателя. Одна передача числа прав на объект не даёт. Нужен также механизм наследования.

### Строки 102–106

~~~text
102      STARTUPINFOW info{};
103      info.cb = sizeof info;
104      PROCESS_INFORMATION process{};
105      // Второй конец остаётся ненаследуемым. Родитель запускает детей по очереди,
106      // но ждёт их только после запуска обоих.
~~~

{} обнуляет поля структур. cb сообщает Windows размер STARTUPINFO. PROCESS_INFORMATION получит дескрипторы процесса и первичного потока. Они разные, у каждого свой срок жизни.

### Строки 107–109

~~~text
107      require(SetHandleInformation(end, HANDLE_FLAG_INHERIT, HANDLE_FLAG_INHERIT), "Enable inheritance");
108      BOOL ok = CreateProcessW(exe, args.data(), nullptr, nullptr, TRUE, 0,
109                               nullptr, nullptr, &info, &process);
~~~

Маска HANDLE_FLAG_INHERIT определяет изменяемый бит, третий аргумент устанавливает его. TRUE разрешает CreateProcess наследование наследуемых дескрипторов. args.data() в C++17 даёт изменяемый буфер. Важно, что второй конец канала в этот момент не наследуется.

### Строки 110–115

~~~text
110      DWORD code = GetLastError();
111      if (ok) { child.value = process.hProcess; CloseHandle(process.hThread); }
112      require(SetHandleInformation(end, HANDLE_FLAG_INHERIT, 0), "Disable inheritance");
113      if (!ok) { SetLastError(code); require(false, "CreateProcess"); }
~~~

Дескриптор процесса оставляем для ожидания, первичного потока закрываем сразу. CloseHandle не останавливает сам поток. Флаг наследования снимаем. Сохранённый код ошибки восстанавливаем, чтобы require сообщил причину именно сбоя запуска.

### Строки 116–121

~~~text
116  bool equalFiles() {
117      std::ifstream src("input.txt", std::ios::binary), dst("copy.bin", std::ios::binary);
118      using It = std::istreambuf_iterator<char>;
119      return src && dst && std::equal(It(src), It(), It(dst), It());
~~~

В бинарном режиме нет преобразования переводов строки. It(src) начинает чтение, It() означает конец. Четыре итератора сравнивают и содержимое, и длины. Одного равенства числа байтов для доказательства совпадения недостаточно.

### Строки 122–126

~~~text
122  void parent() {
123      // Уникальное имя исключает попадание сообщения в соседний запуск.
124      const std::wstring slotName = L"\\\\.\\mailslot\\PM01_" + std::to_wstring(GetCurrentProcessId());
125      Handle slot(CreateMailslotW(slotName.c_str(), 8, 3000, nullptr));
126      require(slot.value != INVALID_HANDLE_VALUE, "CreateMailslot");
~~~

В имени ящика точка означает этот компьютер, PID разделяет одновременные запуски. 8 ограничивает размер одного сообщения в байтах, 3000 — ожидание чтения в миллисекундах. Сама граница рассылки обеспечивается адресом и одним вызовом записи. Имена файлов всё равно общие для одной папки.

### Строки 127–129

~~~text
127      Handle in, out, consumer, producer;
128      require(CreatePipe(&in.value, &out.value, nullptr, 0), "CreatePipe");
129      try {
~~~

CreatePipe через два адреса возвращает сначала конец чтения, затем записи. nullptr даёт исходно ненаследуемые дескрипторы. Ноль оставляет системе выбор размера буфера.

### Строки 130–133

~~~text
130          start(consumer, L"read", in.value, slotName);
131          in.close();
132          start(producer, L"write", out.value, slotName);
133          out.close(); // Иначе читатель не увидит конец потока.
~~~

Сначала запускается потребитель. Он может ждать данные, пока родитель запускает производителя. Свои копии родитель закрывает. Если оставить out открытым, получатель продолжит ждать данные, а родитель будет ждать получателя.

### Строки 134–139

~~~text
134      } catch (...) {
135          in.close(); out.close();
136          if (consumer.value) WaitForSingleObject(consumer.value, 3000);
137          if (producer.value) WaitForSingleObject(producer.value, 3000);
138          throw;
~~~

Если второй запуск сорвался, закрытие концов разблокирует уже запущенного ребёнка. Ожидание ограничено тремя секундами для каждого существующего процесса. throw без аргумента повторно передаёт исходное исключение.

### Строки 140–146

~~~text
140      HANDLE children[] = {consumer.value, producer.value};
141      require(WaitForMultipleObjects(2, children, TRUE, INFINITE) == WAIT_OBJECT_0, "Wait for children");
142      for (HANDLE child : children) {
143          DWORD result = 0;
144          require(GetExitCodeProcess(child, &result), "GetExitCodeProcess");
145          if (result) throw std::runtime_error("Child process failed. Check input.txt and output permissions.");
~~~

TRUE требует завершения обоих, INFINITE не задаёт тайм-аут. Успех ожидания не доказывает успех копирования. GetExitCodeProcess возвращает признак получения кода, сам код попадает в result. Ненулевой код ребёнка считается ошибкой.

### Строки 147–153

~~~text
147      unsigned long long bytes = 0;
148      DWORD got = 0;
149      require(ReadFile(slot.value, &bytes, sizeof bytes, &got, nullptr) && got == sizeof bytes, "Read status");
150      if (!equalFiles()) throw std::runtime_error("Files differ");
151      std::cout << "Mailslot: " << bytes << " bytes. input.txt == copy.bin. OK\n";
~~~

Проверяются длина сообщения и содержимое файлов. Само значение bytes здесь только сообщается, отдельно с длиной файла оно не сравнивается. При ошибке копирования родитель не должен печатать успешный итог.

### Строки 154–161

~~~text
154  int wmain(int argc, wchar_t** argv) {
155      try {
156          if (argc == 1) parent();
157          else if (argc == 4) {
158              HANDLE end = reinterpret_cast<HANDLE>(static_cast<uintptr_t>(std::stoull(argv[2])));
159              if (std::wstring(argv[1]) == L"read") reader(end, argv[3]);
160              else if (std::wstring(argv[1]) == L"write") writer(end);
161              else return 2;
~~~

wmain получает широкие строки. При argc = 1 есть только имя программы. При argc = 4 добавляются роль, дескриптор и имя ящика. stoull читает число, затем выполняется обратное преобразование к HANDLE. Роль выбирает функцию, поэтому дети не создают новую пару процессов.

### Строки 162–168

~~~text
162          } else return 2;
163          return 0;
164      } catch (const std::exception& e) {
165          std::cerr << e.what() << '\n';
166          return 1;
~~~

Код 2 сообщает неверный режим запуска. При обычном завершении возвращается 0. Исключения ловятся по константной ссылке без копирования и приводят к коду 1, который увидит родитель.

## Самопроверка

**Почему сравнение input.txt и copy.bin не проверяет сортировку?**

Оно проверяет передачу. Для проверки сортировки отдельно смотрю sorted.txt — значения должны идти по возрастанию с сохранением повторов и количества.

**Как объяснить программу за полминуты?**

Родитель создаёт канал и локальный ящик, запускает две копии программы с разными ролями. Один ребёнок читает файл и пишет в канал, другой читает канал и создаёт копию. Родитель закрывает лишние дескрипторы, ждёт обоих, проверяет коды, сообщение и файлы.

**Почему не дождаться первого сразу после start?**

Первый ждёт данные от второго. Если родитель в это время ждёт первого, до запуска второго дело никогда не дойдёт. При обратном порядке большой файл мог бы заполнить буфер до появления читателя.
