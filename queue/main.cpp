#include <windows.h>
#include <thread>
#include <queue>
#include <iostream>
#include <stdexcept>
#include <exception>

// Ограниченная очередь, один производитель и один потребитель.
struct Buffer {
    HANDLE freeSlots=CreateSemaphoreW(nullptr,10,10,nullptr);
    HANDLE filled=CreateSemaphoreW(nullptr,0,10,nullptr);
    HANDLE guard=CreateMutexW(nullptr,FALSE,nullptr);
    std::queue<int> items;
    ~Buffer() { for (HANDLE h:{freeSlots,filled,guard}) if(h) CloseHandle(h); }
    static void take(HANDLE h) {
        if (WaitForSingleObject(h,5000)!=WAIT_OBJECT_0) throw std::runtime_error("Wait failed");
    }
    void exchange(bool put,int& value) {
        take(put?freeSlots:filled);
        take(guard);
        if (put) items.push(value);
        else { value=items.front();items.pop(); }
        if (!ReleaseMutex(guard) || !ReleaseSemaphore(put?filled:freeSlots,1,nullptr))
            throw std::runtime_error("Release failed");
    }
};
int main(){
    Buffer b;
    if(!b.freeSlots||!b.filled||!b.guard) return 1;
    int sum=0,count=0;
    std::exception_ptr error;
    std::thread consumer([&]{
        try {
            for (;;) {
                int value=0;
                b.exchange(false,value);
                if (value==-1) break;
                sum+=value; ++count;
            }
        } catch (...) { error=std::current_exception(); }
    });
    try {
        for(int i=1;i<=100;++i) b.exchange(true,i);
        int end=-1;
        b.exchange(true,end);
    } catch (const std::exception& e){ std::cerr<<e.what();consumer.join();return 2; }
    consumer.join();
    std::cout<<"Received="<<count<<" Sum="<<sum<<"\n";
    return !error && count==100 && sum==5050?0:3;
}
