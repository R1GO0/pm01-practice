#include <condition_variable>
#include <fstream>
#include <iostream>
#include <mutex>
#include <queue>
#include <string>
#include <thread>
#include <cctype>

// Поддерживаем до 10 строк. Закрытая очередь всё ещё отдаёт накопленные записи.
class Channel {
    std::queue<std::string> items;
    std::mutex guard;
    std::condition_variable changed;
    bool closed=false;
public:
    void put(std::string line) {
        std::unique_lock<std::mutex> lock(guard);
        changed.wait(lock,[&]{return items.size()<10;});
        items.push(std::move(line));
        changed.notify_all();
    }
    bool take(std::string& line) {
        std::unique_lock<std::mutex> lock(guard);
        changed.wait(lock,[&]{return closed || !items.empty();});
        if(items.empty())return false;
        line=std::move(items.front());
        items.pop();
        changed.notify_all();
        return true;
    }
    void close(){
        std::lock_guard<std::mutex> lock(guard);
        closed=true;
        changed.notify_all();
    }
};
int main(){
    std::ifstream input("input.txt");
    if(!input){std::cerr<<"Cannot read input.txt\n";return 1;}
    std::ofstream output("upper.txt");
    if(!output){std::cerr<<"Cannot create upper.txt\n";return 2;}
    Channel raw, ready;
    int count=0;
    std::thread reader([&]{
        std::string line;
        while(std::getline(input,line))raw.put(line);
        raw.close();
    });
    std::thread processor([&]{
        std::string line;
        while(raw.take(line)){
            for(char& c:line)c=static_cast<char>(std::toupper(static_cast<unsigned char>(c)));
            ready.put(line);
        }
        ready.close();
    });
    std::thread writer([&]{
        std::string line;
        while(ready.take(line)){output<<line<<'\n';++count;}
    });
    reader.join();
    processor.join();
    writer.join();
    output.close();
    if(input.bad() || !output){std::cerr<<"I/O error\n";return 3;}
    std::cout<<"Lines="<<count<<"\n";
}
