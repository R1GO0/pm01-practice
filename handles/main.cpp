#include <windows.h>
#include <iostream>
#include <fstream>
#include <string>

bool duplicate(HANDLE original,HANDLE* copy) {
    return DuplicateHandle(GetCurrentProcess(),original,GetCurrentProcess(),copy,
                           0,FALSE,DUPLICATE_SAME_ACCESS)!=0;
}
bool writeLine(HANDLE h,const std::string& text) {
    DWORD n=0;
    return WriteFile(h,text.data(),static_cast<DWORD>(text.size()),&n,nullptr) && n==text.size();
}
int main() {
    HANDLE mutex=CreateMutexW(nullptr,FALSE,nullptr), second=nullptr;
    if (!mutex) return 1;
    bool ok=duplicate(mutex,&second);
    CloseHandle(mutex);
    if (!ok) return 2;
    DWORD state=WaitForSingleObject(second,2000);
    if (state!=WAIT_OBJECT_0 && state!=WAIT_ABANDONED) { CloseHandle(second);return 3; }
    std::cout<<"Mutex available after first close\n";
    ok=ReleaseMutex(second)!=0;
    CloseHandle(second);
    if (!ok) return 4;

    HANDLE file=CreateFileW(L"handles-demo.txt",GENERIC_WRITE,0,nullptr,CREATE_ALWAYS,0,nullptr);
    if (file==INVALID_HANDLE_VALUE) return 5;
    HANDLE copy=nullptr;
    ok=duplicate(file,&copy);
    if (!ok) { CloseHandle(file);return 6; }
    ok=writeLine(file,"first\n");
    CloseHandle(file);
    if (ok) ok=writeLine(copy,"second\n");
    CloseHandle(copy);
    std::ifstream input("handles-demo.txt");
    std::string a,b;
    if (!ok || !std::getline(input,a) || !std::getline(input,b) || a!="first" || b!="second") return 7;
    std::cout<<"File: "<<a<<", "<<b<<"\n";
}
