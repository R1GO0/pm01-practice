#include <windows.h>
#include <string>
#include <iostream>

const int meals = 3;
const wchar_t* fileName = L"meals.txt";

bool writeMeal(int id, int round) {
    HANDLE file = CreateFileW(fileName, GENERIC_READ | GENERIC_WRITE, 0,
        nullptr, OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
    if (file == INVALID_HANDLE_VALUE) return false;

    char history[2048];
    DWORD size = 0, written = 0;
    bool ok = ReadFile(file, history, sizeof(history), &size, nullptr) != 0;
    int number = 1;
    for (DWORD i = 0; i < size; ++i)
        if (history[i] == '\n') ++number;

    std::string line = std::to_string(number) + " philosopher " + std::to_string(id + 1)
        + " meal " + std::to_string(round) + " PID " + std::to_string(GetCurrentProcessId()) + "\r\n";
    if (ok && size < sizeof(history))
        ok = WriteFile(file, line.data(), static_cast<DWORD>(line.size()), &written, nullptr)
             && written == line.size();
    else ok = false;
    CloseHandle(file);
    return ok;
}

DWORD WINAPI eat(void* data) {
    int id = *static_cast<int*>(data);
    int left = id, right = (id + 1) % 3;
    if (left > right) std::swap(left, right);
    const wchar_t* names[] = {L"Local\\PM25Fork0", L"Local\\PM25Fork1", L"Local\\PM25Fork2"};
    HANDLE first = CreateMutexW(nullptr, FALSE, names[left]);
    HANDLE second = CreateMutexW(nullptr, FALSE, names[right]);
    HANDLE journal = CreateMutexW(nullptr, FALSE, L"Local\\PM25Journal");
    if (!first || !second || !journal) return 1;

    bool ok = true;
    for (int round = 1; round <= meals && ok; ++round) {
        Sleep(25 + id * 7);
        HANDLE locks[] = {first, second, journal};
        DWORD status = WaitForMultipleObjects(3, locks, TRUE, 10000);
        if (status != WAIT_OBJECT_0) return 2;
        ok = writeMeal(id, round);
        ReleaseMutex(journal);
        ReleaseMutex(second);
        ReleaseMutex(first);
    }
    CloseHandle(journal);
    CloseHandle(second);
    CloseHandle(first);
    return ok ? 0 : 3;
}

int wmain(int argc, wchar_t* argv[]) {
    if (argc == 2) {
        int id = _wtoi(argv[1]);
        if (id < 0 || id >= 3) return 1;
        HANDLE thread = CreateThread(nullptr, 0, eat, &id, 0, nullptr);
        if (!thread) return 2;
        WaitForSingleObject(thread, INFINITE);
        DWORD code = 1;
        GetExitCodeThread(thread, &code);
        CloseHandle(thread);
        return static_cast<int>(code);
    }

    HANDLE file = CreateFileW(fileName, GENERIC_WRITE, 0, nullptr, CREATE_ALWAYS, 0, nullptr);
    if (file == INVALID_HANDLE_VALUE) return 3;
    CloseHandle(file);
    wchar_t exe[MAX_PATH];
    DWORD length = GetModuleFileNameW(nullptr, exe, MAX_PATH);
    if (!length || length >= MAX_PATH) return 4;
    HANDLE children[3] = {};
    int count = 0;
    for (int id = 0; id < 3; ++id) {
        std::wstring cmd = L"\"" + std::wstring(exe) + L"\" " + std::to_wstring(id);
        STARTUPINFOW start = {};
        start.cb = sizeof(start);
        PROCESS_INFORMATION info = {};
        if (!CreateProcessW(exe, cmd.data(), nullptr, nullptr, FALSE, 0,
                            nullptr, nullptr, &start, &info)) break;
        children[count++] = info.hProcess;
        CloseHandle(info.hThread);
    }
    bool ok = count == 3;
    for (int i = 0; i < count; ++i) {
        WaitForSingleObject(children[i], INFINITE);
        DWORD code = 1;
        GetExitCodeProcess(children[i], &code);
        if (code != 0) ok = false;
        CloseHandle(children[i]);
    }
    std::cout << (ok ? "Done: 9 records in meals.txt" : "Error") << std::endl;
    return ok ? 0 : 5;
}
