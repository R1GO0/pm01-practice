# Конвейер обработки файла · C++17 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 11–16

~~~text
 11  class Channel {
 12      std::queue<std::string> items;
 13      std::mutex guard;
 14      std::condition_variable changed;
 15      bool closed=false;
 16  public:
~~~

Канал объединяет очередь строк, мьютекс, условную переменную и признак закрытия. Все решения о состоянии очереди принимаются под тем же мьютексом.

### Строки 17–22

~~~text
 17      void put(std::string line) {
 18          std::unique_lock<std::mutex> lock(guard);
 19          changed.wait(lock,[&]{return items.size()<10;});
 20          items.push(std::move(line));
 21          changed.notify_all();
~~~

unique_lock можно временно отпускать. wait освобождает мьютекс на время сна и снова захватывает перед проверкой. Предикат защищает от ложных пробуждений. При 10 строках производитель ждёт. move позволяет передать содержимое строки без обязательного копирования.

### Строки 23–31

~~~text
 23      bool take(std::string& line) {
 24          std::unique_lock<std::mutex> lock(guard);
 25          changed.wait(lock,[&]{return closed || !items.empty();});
 26          if(items.empty())return false;
 27          line=std::move(items.front());
 28          items.pop();
 29          changed.notify_all();
 30          return true;
~~~

Читателя будят данные или закрытие. Если после пробуждения пусто, новых данных уже не будет. При closed и непустой очереди накопленные строки продолжают выдаваться. Значение извлекают до pop, чтобы не обращаться к уничтоженному элементу.

### Строки 32–37

~~~text
 32      void close(){
 33          std::lock_guard<std::mutex> lock(guard);
 34          closed=true;
 35          changed.notify_all();
~~~

close устанавливает флаг под защитой и будит ожидающих. Без уведомления последний читатель мог бы спать вечно. В этой схеме закрывает очередь её единственный производитель после всех put.

### Строки 38–49

~~~text
 38  int main(){
 39      std::ifstream input("input.txt");
 40      if(!input){std::cerr<<"Cannot read input.txt\n";return 1;}
 41      std::ofstream output("upper.txt");
 42      if(!output){std::cerr<<"Cannot create upper.txt\n";return 2;}
 43      Channel raw, ready;
 44      int count=0;
 45      std::thread reader([&]{
 46          std::string line;
 47          while(std::getline(input,line))raw.put(line);
 48          raw.close();
~~~

До запуска проверяются оба файла. Две очереди разделяют три этапа. Читатель передаёт каждую строку в raw и закрывает её даже при пустом файле.

### Строки 50–57

~~~text
 50      std::thread processor([&]{
 51          std::string line;
 52          while(raw.take(line)){
 53              for(char& c:line)c=static_cast<char>(std::toupper(static_cast<unsigned char>(c)));
 54              ready.put(line);
 56          ready.close();
~~~

Обработчик получает данные из raw и отправляет их в ready. Приведение к unsigned char даёт toupper допустимый аргумент. Это побайтовое преобразование подходит для латиницы, русскую строку UTF-8 оно полноценно не переведёт.

### Строки 58–68

~~~text
 58      std::thread writer([&]{
 59          std::string line;
 60          while(ready.take(line)){output<<line<<'\n';++count;}
 62      reader.join();
 63      processor.join();
 64      writer.join();
 65      output.close();
 66      if(input.bad() || !output){std::cerr<<"I/O error\n";return 3;}
 67      std::cout<<"Lines="<<count<<"\n";
~~~

Только писатель меняет count и пишет в файл. После join закрытие завершает буферизованный вывод, затем проверяются ошибки. Каждая строка получает перевод строки, даже если исходный файл заканчивался без него.

## Самопроверка

**Что будет с пустым файлом?**

Читатель закроет raw, обработчик получит false и закроет ready. Писатель получит false и закончит с нулевым счётчиком.
