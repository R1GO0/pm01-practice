# Производитель и потребитель · C++17 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 8–14

~~~text
  8  // Ограниченная очередь, один производитель и один потребитель.
  9  struct Buffer {
 10      HANDLE freeSlots=CreateSemaphoreW(nullptr,10,10,nullptr);
 11      HANDLE filled=CreateSemaphoreW(nullptr,0,10,nullptr);
 12      HANDLE guard=CreateMutexW(nullptr,FALSE,nullptr);
 13      std::queue<int> items;
 14      ~Buffer() { for (HANDLE h:{freeSlots,filled,guard}) if(h) CloseHandle(h); }
~~~

Сначала 10 свободных мест и 0 готовых значений. Семафор хранит количество разрешений. Мьютекс допускает одного владельца к самой очереди. Деструктор закрывает созданные дескрипторы после завершения работы.

### Строки 15–17

~~~text
 15      static void take(HANDLE h) {
 16          if (WaitForSingleObject(h,5000)!=WAIT_OBJECT_0) throw std::runtime_error("Wait failed");
~~~

take ждёт не более 5000 мс. Успешное ожидание семафора расходует разрешение. Поток сначала резервирует свободное место или готовый элемент, только затем входит под мьютекс.

### Строки 18–22

~~~text
 18      void exchange(bool put,int& value) {
 19          take(put?freeSlots:filled);
 20          take(guard);
 21          if (put) items.push(value);
 22          else { value=items.front();items.pop(); }
~~~

put выбирает направление. int& нужен, чтобы вернуть прочитанное число через параметр. front читает первый элемент, pop удаляет его. Порядок FIFO сохраняется.

### Строки 23–26

~~~text
 23          if (!ReleaseMutex(guard) || !ReleaseSemaphore(put?filled:freeSlots,1,nullptr))
 24              throw std::runtime_error("Release failed");
~~~

После изменения отпускается мьютекс и добавляется разрешение противоположному семафору. Нельзя ждать заполнения пустой очереди под захваченным мьютексом — производитель не смог бы туда войти.

### Строки 27–34

~~~text
 27  int main(){
 28      Buffer b;
 29      if(!b.freeSlots||!b.filled||!b.guard) return 1;
 30      int sum=0,count=0;
 31      std::exception_ptr error;
 32      std::thread consumer([&]{
 33          try {
 34              for (;;) {
~~~

В main отдельный поток извлекает значения. Ссылка на общие переменные допустима, потому что main ждёт завершения. Исключение из потока не переходит автоматически в main, поэтому сохраняется exception_ptr.

### Строки 35–43

~~~text
 35                  int value=0;
 36                  b.exchange(false,value);
 37                  if (value==-1) break;
 38                  sum+=value; ++count;
 40          } catch (...) { error=std::current_exception(); }
 42      try {
 43          for(int i=1;i<=100;++i) b.exchange(true,i);
~~~

Маркер −1 не участвует в сумме. Он безопасен именно для диапазона 1…100. За счёт FIFO он попадает к потребителю после всех чисел. При ошибке производителя поток всё равно присоединяется.

### Строки 44–50

~~~text
 44          int end=-1;
 45          b.exchange(true,end);
 46      } catch (const std::exception& e){ std::cerr<<e.what();consumer.join();return 2; }
 47      consumer.join();
 48      std::cout<<"Received="<<count<<" Sum="<<sum<<"\n";
 49      return !error && count==100 && sum==5050?0:3;
~~~

После join проверяются отсутствие ошибки, количество и сумма. 100 × 101 / 2 = 5050. Одна сумма не доказывает, что в последовательности нет пропусков и дублей.

## Самопроверка

**Почему не хватит одного мьютекса?**

Он не сообщает, есть ли данные и свободное место. Семафоры дают возможность ждать нужного состояния без постоянного опроса.
