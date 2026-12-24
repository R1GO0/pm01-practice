# Дублирование дескрипторов · C++17 · Разбор для защиты

Номера относятся к отдельному архиву задания. Сначала попробуй объяснить фрагмент вслух, затем сверь ответ с абзацем под ним. Пустые строки и отдельные скобки в цитатах пропущены.

[main.cpp](#maincpp) · [Самопроверка](#самопроверка)

## main.cpp

Файл в архиве — «main.cpp».

### Строки 6–9

~~~text
  6  bool duplicate(HANDLE original,HANDLE* copy) {
  7      return DuplicateHandle(GetCurrentProcess(),original,GetCurrentProcess(),copy,
  8                             0,FALSE,DUPLICATE_SAME_ACCESS)!=0;
~~~

DuplicateHandle получает процесс-источник и процесс-получатель. Здесь оба текущие. Выходной HANDLE* позволяет функции записать новый дескриптор. FALSE выключает наследование, SAME_ACCESS копирует права.

### Строки 10–14

~~~text
 10  bool writeLine(HANDLE h,const std::string& text) {
 11      DWORD n=0;
 12      return WriteFile(h,text.data(),static_cast<DWORD>(text.size()),&n,nullptr) && n==text.size();
 14  int main() {
~~~

В WriteFile длина задана в байтах, &n получает фактическое количество. При неполной записи функция сообщает неуспех, повторной дозаписи в этом коротком примере нет.

### Строки 15–19

~~~text
 15      HANDLE mutex=CreateMutexW(nullptr,FALSE,nullptr), second=nullptr;
 16      if (!mutex) return 1;
 17      bool ok=duplicate(mutex,&second);
 18      CloseHandle(mutex);
 19      if (!ok) return 2;
~~~

Создаётся мьютекс без начального владельца. Закрытие оригинала после дублирования не уничтожает объект, потому что вторая ссылка остаётся открытой.

### Строки 20–26

~~~text
 20      DWORD state=WaitForSingleObject(second,2000);
 21      if (state!=WAIT_OBJECT_0 && state!=WAIT_ABANDONED) { CloseHandle(second);return 3; }
 22      std::cout<<"Mutex available after first close\n";
 23      ok=ReleaseMutex(second)!=0;
 24      CloseHandle(second);
 25      if (!ok) return 4;
~~~

WAIT_OBJECT_0 означает получение мьютекса. WAIT_ABANDONED также передаёт владение, но предупреждает о гибели предыдущего владельца. В реальной задаче пришлось бы проверить защищённые данные. ReleaseMutex снимает владение, CloseHandle закрывает ссылку.

### Строки 27–31

~~~text
 27      HANDLE file=CreateFileW(L"handles-demo.txt",GENERIC_WRITE,0,nullptr,CREATE_ALWAYS,0,nullptr);
 28      if (file==INVALID_HANDLE_VALUE) return 5;
 29      HANDLE copy=nullptr;
 30      ok=duplicate(file,&copy);
 31      if (!ok) { CloseHandle(file);return 6; }
~~~

CREATE_ALWAYS перезаписывает демонстрационный файл. При неудаче дублирования исходный дескриптор надо закрыть. Обе ссылки указывают на один открытый файловый объект и разделяют текущую позицию.

### Строки 32–40

~~~text
 32      ok=writeLine(file,"first\n");
 33      CloseHandle(file);
 34      if (ok) ok=writeLine(copy,"second\n");
 35      CloseHandle(copy);
 36      std::ifstream input("handles-demo.txt");
 37      std::string a,b;
 38      if (!ok || !std::getline(input,a) || !std::getline(input,b) || a!="first" || b!="second") return 7;
 39      std::cout<<"File: "<<a<<", "<<b<<"\n";
~~~

После first позиция уже за первой строкой. Закрываем исходную ссылку, через дубликат пишем second. Повторное чтение двумя getline проверяет, что первая строка осталась на месте.

## Самопроверка

**Создаёт ли DuplicateHandle копию файла?**

Нет. Дублируется запись о доступе к тому же объекту. Для независимой копии данных надо отдельно прочитать и записать байты.
