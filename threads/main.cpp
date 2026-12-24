#define _WIN32_WINNT 0x0602
#include <windows.h>
#include <iostream>

struct Shared {
    CRITICAL_SECTION lock{};
    SYNCHRONIZATION_BARRIER barrier{};
    HANDLE start=nullptr;
    int counter=0;
};
DWORD WINAPI worker(void* raw) {
    auto& s=*static_cast<Shared*>(raw);
    if (WaitForSingleObject(s.start,INFINITE)!=WAIT_OBJECT_0) return 1;
    for (int i=0;i<10000;i++) {
        EnterCriticalSection(&s.lock);
        ++s.counter;
        LeaveCriticalSection(&s.lock);
    }
    EnterSynchronizationBarrier(&s.barrier,0);
    return 0;
}
int main() {
    Shared s;
    InitializeCriticalSection(&s.lock);
    if (!InitializeSynchronizationBarrier(&s.barrier,2,-1)) {
        DeleteCriticalSection(&s.lock);return 1;
    }
    s.start=CreateEventW(nullptr,TRUE,FALSE,nullptr);
    HANDLE jobs[2]{};
    int created=0;
    if (s.start) for (;created<2;++created) {
        jobs[created]=CreateThread(nullptr,0,worker,&s,0,nullptr);
        if (!jobs[created]) break;
    }
    // Если появился только один поток, главный сам становится вторым участником барьера.
    if (created && !SetEvent(s.start)) { std::cerr<<GetLastError();ExitProcess(2); }
    if (created==1) EnterSynchronizationBarrier(&s.barrier,0);
    if (created && WaitForMultipleObjects(created,jobs,TRUE,INFINITE)!=WAIT_OBJECT_0) ExitProcess(3);
    for (int i=0;i<created;++i) CloseHandle(jobs[i]);
    if (s.start) CloseHandle(s.start);
    DeleteSynchronizationBarrier(&s.barrier);
    DeleteCriticalSection(&s.lock);
    std::cout<<"Counter = "<<s.counter<<"\n";
    return created==2 && s.counter==20000 ? 0 : 4;
}
