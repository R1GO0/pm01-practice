#include <windows.h>
#include <lmcons.h>
#include <iostream>
#include <iomanip>
#include <fcntl.h>
#include <io.h>
#pragma comment(lib, "Advapi32.lib")

int main() {
    _setmode(_fileno(stdout), _O_U16TEXT);
    auto seconds = GetTickCount64() / 1000;
    SYSTEMTIME local{};
    GetLocalTime(&local);
    wchar_t host[MAX_COMPUTERNAME_LENGTH+1]{}, user[UNLEN+1]{};
    DWORD hn = MAX_COMPUTERNAME_LENGTH+1, un = UNLEN+1;
    MEMORYSTATUSEX ram{};
    ram.dwLength = sizeof ram;
    ULARGE_INTEGER available{};
    if (!GetComputerNameW(host, &hn) || !GetUserNameW(user, &un)
        || !GlobalMemoryStatusEx(&ram) || !GetDiskFreeSpaceExW(L".", &available, nullptr, nullptr)) {
        auto error = GetLastError();
        std::wcerr << L"Win32 error " << error << L"\n";
        return 1;
    }
    std::wcout << L"Компьютер: " << host << L"\nПользователь: " << user
        << L"\nВремя работы Windows: " << seconds/86400 << L" дн. "
        << seconds/3600%24 << L" ч. " << seconds/60%60 << L" мин. " << seconds%60 << L" с.\n"
        << std::setfill(L'0') << std::setw(2) << local.wDay << L"." << std::setw(2) << local.wMonth
        << L"." << local.wYear << L" " << std::setw(2) << local.wHour << L":" << std::setw(2)
        << local.wMinute << L":" << std::setw(2) << local.wSecond
        << L"\nДоступная ОЗУ, МиБ: " << ram.ullAvailPhys/(1024*1024)
        << L"\nДоступно на текущем диске, МиБ: " << available.QuadPart/(1024*1024) << L"\n";
}
