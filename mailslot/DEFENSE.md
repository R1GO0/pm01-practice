# Почтовый ящик и журнал · C++17 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 6–9

~~~text
  6  int main() {
  7      const std::wstring address=L"\\\\.\\mailslot\\study_log_"+std::to_wstring(GetCurrentProcessId());
  8      HANDLE box=CreateMailslotW(address.c_str(),256,2000,nullptr);
  9      if(box==INVALID_HANDLE_VALUE) {std::cerr<<GetLastError();return 1;}
~~~

Адрес с точкой направляет сообщения на этот компьютер, PID разделяет запуски. 256 — максимум байтов в сообщении, 2000 — время ожидания чтения в миллисекундах. Невалидный результат сравнивается с INVALID_HANDLE_VALUE.

### Строки 10–13

~~~text
 10      HANDLE sender=CreateFileW(address.c_str(),GENERIC_WRITE,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr);
 11      if(sender==INVALID_HANDLE_VALUE) {std::cerr<<GetLastError();CloseHandle(box);return 2;}
 12      std::ofstream log("events.txt",std::ios::app);
 13      std::cout<<"Enter a message (max 256 bytes), empty line ends the session.\n";
~~~

Получатель создаёт ящик, отправитель открывает его по имени на запись. Это разные дескрипторы. При неудаче второго открытия первый закрывается. ios::app дописывает журнал без уничтожения старых записей.

### Строки 14–17

~~~text
 14      std::string line;
 15      bool ok=log.good();
 16      while(ok && std::getline(std::cin,line) && !line.empty()){
 17          if(line.size()>256){std::cout<<"Too long\n";continue;}
~~~

getline сохраняет пробелы. Пустая строка завершает цикл. size измеряет байты std::string, поэтому число символов может быть меньше. Слишком длинное сообщение пропускается без записи.

### Строки 18–22

~~~text
 18          DWORD sent=0, size=0;
 19          char buffer[256];
 20          ok=WriteFile(sender,line.data(),static_cast<DWORD>(line.size()),&sent,nullptr)
 21             && sent==line.size() && ReadFile(box,buffer,sizeof buffer,&size,nullptr);
 22          if(ok) {
~~~

WriteFile сообщает фактическую длину через sent. Цепочка && останавливается при неудаче, поэтому после провала отправки чтение не начинается. Буфер равен максимальному размеру сообщения.

### Строки 23–28

~~~text
 23              std::string received(buffer,size);
 24              std::cout<<"Received: "<<received<<"\n";
 25              log<<received<<std::endl;
 26              ok=received==line && log.good();
~~~

Полученная строка создаётся по длине size, завершающий ноль не требуется. endl также сбрасывает буфер журнала. Успех требует совпадения сообщения и исправного потока вывода.

### Строки 29–33

~~~text
 29      CloseHandle(sender);
 30      CloseHandle(box);
 31      if(!ok){std::cerr<<"Log or delivery failed\n";return 3;}
 32      return 0;
~~~

Оба дескриптора закрываются и после неудачи в цикле. Сценарий показывает отправителя и получателя в одном процессе. Обратного подтверждения через сам ящик здесь нет.

## Самопроверка

**Как отправить ответ?**

Ящик однонаправленный. Для ответа нужен второй адрес и отдельная договорённость, кто его читает.
