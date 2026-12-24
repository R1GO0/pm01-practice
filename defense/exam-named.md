# Именованный канал Windows · C++17 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 8–13

~~~text
  8  int main() {
  9      const std::wstring name=L"\\\\.\\pipe\\Study_" + std::to_wstring(GetCurrentProcessId());
 10      HANDLE server=CreateNamedPipeW(name.c_str(),PIPE_ACCESS_DUPLEX,
 11          PIPE_TYPE_MESSAGE|PIPE_READMODE_MESSAGE|PIPE_NOWAIT|PIPE_REJECT_REMOTE_CLIENTS,
 12          1,1024,1024,3000,nullptr);
 13      if(server==INVALID_HANDLE_VALUE){std::cerr<<GetLastError();return 1;}
~~~

PID делает локальное имя уникальным между запусками. DUPLEX открывает обмен в обе стороны. MESSAGE сохраняет границы сообщений. NOWAIT относится к серверу. Удалённые клиенты отвергаются, максимум один экземпляр.

### Строки 14–24

~~~text
 14      bool clientOk=false;
 15      std::thread client([&]{
 16          HANDLE h=CreateFileW(name.c_str(),GENERIC_READ|GENERIC_WRITE,0,nullptr,OPEN_EXISTING,0,nullptr);
 17          if(h==INVALID_HANDLE_VALUE) return;
 18          DWORD n=0;
 19          char reply[64]{};
 20          if(WriteFile(h,"hello",5,&n,nullptr) && n==5 &&
 21             ReadFile(h,reply,sizeof reply,&n,nullptr))
 22              clientOk=std::string(reply,n)=="ack";
 23          CloseHandle(h);
~~~

Клиент находится в отдельном потоке того же процесса. CreateFileW подключается к уже созданному каналу с правом читать и писать. Клиент отправляет пять байтов hello и ждёт ответ. Строка из буфера создаётся с явной длиной, терминатор не нужен.

### Строки 25–34

~~~text
 25      bool connected=false, serverOk=false;
 26      auto end=GetTickCount64()+5000;
 27      while(GetTickCount64()<end){
 28          if(!connected) {
 29              if(ConnectNamedPipe(server,nullptr)) connected=true;
 30              else {
 31                  DWORD e=GetLastError();
 32                  if(e==ERROR_PIPE_CONNECTED) connected=true;
 33                  else if(e!=ERROR_PIPE_LISTENING) break;
~~~

У сервера своя граница опроса в пять секунд. Клиент может подключиться до ConnectNamedPipe. ERROR_PIPE_CONNECTED тогда означает уже успешное соединение. ERROR_PIPE_LISTENING означает, что надо продолжить ожидание.

### Строки 35–43

~~~text
 36          if(connected){
 37              char msg[64]{};
 38              DWORD n=0;
 39              if(ReadFile(server,msg,sizeof msg,&n,nullptr)){
 40                  if(std::string(msg,n)=="hello")
 41                      serverOk=WriteFile(server,"ack",3,&n,nullptr) && n==3;
 42                  break;
~~~

Когда соединение есть, сервер пытается прочитать сообщение. ERROR_NO_DATA пока допускает повтор. При точном совпадении hello отправляются три байта ack. Проверяется и результат вызова, и длина.

### Строки 44–52

~~~text
 44              if(GetLastError()!=ERROR_NO_DATA) break;
 46          Sleep(5);
 48      CloseHandle(server);
 49      client.join();
 50      if(!clientOk || !serverOk) {std::cerr<<"Transfer failed\n";return 2;}
 51      std::cout<<"Client: hello\nServer: ack\n";
~~~

Sleep уменьшает нагрузку от опроса. После закрытия серверного конца join дожидается клиента. Только затем главный поток читает clientOk. Серверный предел опроса и параметр ожидания именованного канала не являются универсальным тайм-аутом всех операций.

## Самопроверка

**Чем отличается от анонимного канала билета?**

Здесь клиент находит канал по имени и получает ответ по тому же соединению. В билете наследуются два разных конца однонаправленного потока байтов.
