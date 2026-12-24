#include <windows.h>
#include <iostream>
#include <string>
#pragma comment(lib, "User32.lib")

bool stop(int action, int confirmation) {
    return action == IDOK || (action == IDCANCEL && confirmation == IDYES);
}

int main(int argc, char** argv) {
    if (argc == 2 && std::string(argv[1]) == "--check")
        return stop(IDOK,0) && !stop(IDCANCEL,IDNO) && stop(IDCANCEL,IDYES) ? 0 : 1;
    SYSTEMTIME t{};
    GetLocalTime(&t);
    auto start = GetTickCount64();
    for (;;) {
        int action = MessageBoxW(nullptr, L"OK завершает замер. Отмена запросит подтверждение.",
                                 L"Секундомер", MB_OKCANCEL);
        if (!action) { std::cerr << GetLastError(); return 1; }
        int confirmation = 0;
        if (action == IDCANCEL) {
            confirmation = MessageBoxW(nullptr, L"Завершить замер?", L"Подтверждение", MB_YESNO);
            if (!confirmation) { std::cerr << GetLastError(); return 1; }
        }
        if (stop(action, confirmation)) break;
    }
    wchar_t result[160]{};
    swprintf_s(result, L"Старт: %02u:%02u:%02u\nПрошло: %llu мс",
               t.wHour,t.wMinute,t.wSecond,GetTickCount64()-start);
    return MessageBoxW(nullptr,result,L"Результат",MB_OK) ? 0 : 1;
}
