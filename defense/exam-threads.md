# Потоки, событие, критическая секция и барьер · C++17 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 5–10

~~~text
  5  struct Shared {
  6      CRITICAL_SECTION lock{};
  7      SYNCHRONIZATION_BARRIER barrier{};
  8      HANDLE start=nullptr;
  9      int counter=0;
~~~

Shared хранит три разных средства синхронизации. Событие разрешает старт, критическая секция сериализует изменение счётчика, барьер собирает два потока в одной точке.

### Строки 11–13

~~~text
 11  DWORD WINAPI worker(void* raw) {
 12      auto& s=*static_cast<Shared*>(raw);
 13      if (WaitForSingleObject(s.start,INFINITE)!=WAIT_OBJECT_0) return 1;
~~~

WINAPI задаёт соглашение вызова, DWORD — код выхода. CreateThread передаёт адрес как void*. static_cast восстанавливает тип указателя, * даёт объект, auto& не копирует его. Объект в main живёт до завершения работников.

### Строки 14–21

~~~text
 14      for (int i=0;i<10000;i++) {
 15          EnterCriticalSection(&s.lock);
 16          ++s.counter;
 17          LeaveCriticalSection(&s.lock);
 19      EnterSynchronizationBarrier(&s.barrier,0);
 20      return 0;
~~~

++counter читает, увеличивает и записывает. Enter и Leave защищают этот участок. Барьер стоит за пределами секции, иначе первый ждал бы второго, удерживая необходимую ему блокировку.

### Строки 22–28

~~~text
 22  int main() {
 23      Shared s;
 24      InitializeCriticalSection(&s.lock);
 25      if (!InitializeSynchronizationBarrier(&s.barrier,2,-1)) {
 26          DeleteCriticalSection(&s.lock);return 1;
 28      s.start=CreateEventW(nullptr,TRUE,FALSE,nullptr);
~~~

Барьер рассчитан на двух участников. При сбое инициализации уже созданную критическую секцию удаляют. У CreateEventW TRUE задаёт ручной сброс, FALSE означает изначально закрытый проход.

### Строки 29–34

~~~text
 29      HANDLE jobs[2]{};
 30      int created=0;
 31      if (s.start) for (;created<2;++created) {
 32          jobs[created]=CreateThread(nullptr,0,worker,&s,0,nullptr);
 33          if (!jobs[created]) break;
~~~

В jobs сохраняются дескрипторы успешных запусков. created считает их, поэтому при неудаче ожидание не получит пустой дескриптор. Аргумент &s один и тот же для обоих потоков.

### Строки 35–37

~~~text
 35      // Если появился только один поток, главный сам становится вторым участником барьера.
 36      if (created && !SetEvent(s.start)) { std::cerr<<GetLastError();ExitProcess(2); }
 37      if (created==1) EnterSynchronizationBarrier(&s.barrier,0);
~~~

SetEvent разрешает продолжить и тем, кто придёт к ожиданию чуть позже. Если создан один работник, main сам становится вторым участником барьера. Иначе единственный работник ждал бы вечно.

### Строки 38–45

~~~text
 38      if (created && WaitForMultipleObjects(created,jobs,TRUE,INFINITE)!=WAIT_OBJECT_0) ExitProcess(3);
 39      for (int i=0;i<created;++i) CloseHandle(jobs[i]);
 40      if (s.start) CloseHandle(s.start);
 41      DeleteSynchronizationBarrier(&s.barrier);
 42      DeleteCriticalSection(&s.lock);
 43      std::cout<<"Counter = "<<s.counter<<"\n";
 44      return created==2 && s.counter==20000 ? 0 : 4;
~~~

Ожидание всех работников предшествует освобождению ресурсов. CloseHandle освобождает дескриптор, Delete… разрушает объект синхронизации. Ожидается 2 × 10000. INFINITE означает отсутствие автоматического выхода при зависании.

## Самопроверка

**Уберёт ли барьер гонку на счётчике?**

Нет. Он стоит после инкрементов и не разделяет их во времени. Для счётчика нужна критическая секция или атомарная операция.
