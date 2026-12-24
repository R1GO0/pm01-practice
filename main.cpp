#include <windows.h>
#include <fstream>
#include <iostream>
#include <string>

int main() {
    const std::wstring address=L"\\\\.\\mailslot\\study_log_"+std::to_wstring(GetCurrentProcessId());
    HANDLE box=CreateMailslotW(address.c_str(),256,2000,nullptr);
    if(box==INVALID_HANDLE_VALUE) {std::cerr<<GetLastError();return 1;}
    HANDLE sender=CreateFileW(address.c_str(),GENERIC_WRITE,FILE_SHARE_READ,nullptr,OPEN_EXISTING,0,nullptr);
    if(sender==INVALID_HANDLE_VALUE) {std::cerr<<GetLastError();CloseHandle(box);return 2;}
    std::ofstream log("events.txt",std::ios::app);
    std::cout<<"Enter a message (max 256 bytes), empty line ends the session.\n";
    std::string line;
    bool ok=log.good();
    while(ok && std::getline(std::cin,line) && !line.empty()){
        if(line.size()>256){std::cout<<"Too long\n";continue;}
        DWORD sent=0, size=0;
        char buffer[256];
        ok=WriteFile(sender,line.data(),static_cast<DWORD>(line.size()),&sent,nullptr)
           && sent==line.size() && ReadFile(box,buffer,sizeof buffer,&size,nullptr);
        if(ok) {
            std::string received(buffer,size);
            std::cout<<"Received: "<<received<<"\n";
            log<<received<<std::endl;
            ok=received==line && log.good();
        }
    }
    CloseHandle(sender);
    CloseHandle(box);
    if(!ok){std::cerr<<"Log or delivery failed\n";return 3;}
    return 0;
}
