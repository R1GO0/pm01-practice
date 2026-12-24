#include <windows.h>
#include <string>
#include <iostream>
#include <thread>
#pragma comment(lib, "User32.lib")

// Демонстрация клиента и сервера в разных потоках с одним локальным адресом.
int main() {
    const std::wstring name=L"\\\\.\\pipe\\Study_" + std::to_wstring(GetCurrentProcessId());
    HANDLE server=CreateNamedPipeW(name.c_str(),PIPE_ACCESS_DUPLEX,
        PIPE_TYPE_MESSAGE|PIPE_READMODE_MESSAGE|PIPE_NOWAIT|PIPE_REJECT_REMOTE_CLIENTS,
        1,1024,1024,3000,nullptr);
    if(server==INVALID_HANDLE_VALUE){std::cerr<<GetLastError();return 1;}
    bool clientOk=false;
    std::thread client([&]{
        HANDLE h=CreateFileW(name.c_str(),GENERIC_READ|GENERIC_WRITE,0,nullptr,OPEN_EXISTING,0,nullptr);
        if(h==INVALID_HANDLE_VALUE) return;
        DWORD n=0;
        char reply[64]{};
        if(WriteFile(h,"hello",5,&n,nullptr) && n==5 &&
           ReadFile(h,reply,sizeof reply,&n,nullptr))
            clientOk=std::string(reply,n)=="ack";
        CloseHandle(h);
    });
    bool connected=false, serverOk=false;
    auto end=GetTickCount64()+5000;
    while(GetTickCount64()<end){
        if(!connected) {
            if(ConnectNamedPipe(server,nullptr)) connected=true;
            else {
                DWORD e=GetLastError();
                if(e==ERROR_PIPE_CONNECTED) connected=true;
                else if(e!=ERROR_PIPE_LISTENING) break;
            }
        }
        if(connected){
            char msg[64]{};
            DWORD n=0;
            if(ReadFile(server,msg,sizeof msg,&n,nullptr)){
                if(std::string(msg,n)=="hello")
                    serverOk=WriteFile(server,"ack",3,&n,nullptr) && n==3;
                break;
            }
            if(GetLastError()!=ERROR_NO_DATA) break;
        }
        Sleep(5);
    }
    CloseHandle(server);
    client.join();
    if(!clientOk || !serverOk) {std::cerr<<"Transfer failed\n";return 2;}
    std::cout<<"Client: hello\nServer: ack\n";
}
