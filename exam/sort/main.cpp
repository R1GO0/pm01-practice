#define NOMINMAX
#include <windows.h>
#include <iostream>
#include <string>
#include <cstdint>
#include <stdexcept>
#include <fstream>
#include <algorithm>
#include <iterator>
#include <vector>
#include <sstream>

// Каждый дескриптор закрывается один раз, в том числе при исключениях.
struct Handle {
    HANDLE value;
    explicit Handle(HANDLE h = nullptr) : value(h) {}
    Handle(const Handle&) = delete;
    Handle& operator=(const Handle&) = delete;
    ~Handle() { close(); }
    void close() {
        if (value && value != INVALID_HANDLE_VALUE) CloseHandle(value);
        value = nullptr;
    }
};

void require(bool ok, const char* operation) {
    if (!ok) {
        DWORD code = GetLastError();
        throw std::runtime_error(std::string(operation) + " failed, Win32 error " + std::to_string(code));
    }
}

// ReadFile и WriteFile работают с байтами, в том числе с нулевыми.
unsigned long long transfer(HANDLE from, HANDLE to, bool readingPipe) {
    char buffer[4096];
    unsigned long long total = 0;
    for (;;) {
        DWORD count = 0;
        if (!ReadFile(from, buffer, sizeof buffer, &count, nullptr)) {
            if (readingPipe && GetLastError() == ERROR_BROKEN_PIPE) break;
            require(false, "ReadFile");
        }
        if (!count) break;
        DWORD offset = 0;
        while (offset < count) {
            DWORD sent = 0;
            require(WriteFile(to, buffer + offset, count - offset, &sent, nullptr) && sent, "WriteFile");
            offset += sent;
        }
        total += count;
    }
    return total;
}

void writer(HANDLE pipe) {
    Handle out(pipe);
    Handle file(CreateFileW(L"input.txt", GENERIC_READ, FILE_SHARE_READ, nullptr,
                            OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr));
    require(file.value != INVALID_HANDLE_VALUE, "Open input.txt");
    auto bytes = transfer(file.value, out.value, false);
    std::cout << "Writer sent " << bytes << " bytes\n";
}

void reader(HANDLE pipe, const wchar_t* name) {
    Handle in(pipe);
    Handle file(CreateFileW(L"copy.bin", GENERIC_WRITE, 0, nullptr,
                            CREATE_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr));
    require(file.value != INVALID_HANDLE_VALUE, "Create copy.bin");
    auto bytes = transfer(in.value, file.value, true);
    file.close();
    std::ifstream input("copy.bin");
    std::vector<int> numbers;
    std::string token;
    while (input >> token) {
        size_t used = 0;
        int n = std::stoi(token, &used);
        if (used != token.size()) throw std::runtime_error("Expected integers");
        numbers.push_back(n);
    }
    if (input.bad() || numbers.empty()) throw std::runtime_error("No numbers");
    std::sort(numbers.begin(), numbers.end());
    std::ofstream sorted("sorted.txt");
    for (int n : numbers) sorted << n << " ";
    sorted << "\n";
    sorted.close();
    if (!sorted) throw std::runtime_error("Cannot write sorted.txt");
    // Только один локальный адрес и одно уведомление за передачу.
    Handle slot(CreateFileW(name, GENERIC_WRITE, FILE_SHARE_READ, nullptr,
                            OPEN_EXISTING, 0, nullptr));
    require(slot.value != INVALID_HANDLE_VALUE, "Open local mailslot");
    DWORD sent = 0;
    require(WriteFile(slot.value, &bytes, sizeof bytes, &sent, nullptr)
            && sent == sizeof bytes, "Write status");
}

void start(Handle& child, const std::wstring& role, HANDLE end, const std::wstring& slot) {
    wchar_t exe[32768]{};
    DWORD size = GetModuleFileNameW(nullptr, exe, 32768);
    require(size && size < 32768, "GetModuleFileName");
    std::wstring args = L"\"" + std::wstring(exe) + L"\" " + role + L" " +
        std::to_wstring(reinterpret_cast<uintptr_t>(end)) + L" " + slot;
    STARTUPINFOW info{};
    info.cb = sizeof info;
    PROCESS_INFORMATION process{};
    // Второй конец остаётся ненаследуемым. Родитель запускает детей по очереди,
    // но ждёт их только после запуска обоих.
    require(SetHandleInformation(end, HANDLE_FLAG_INHERIT, HANDLE_FLAG_INHERIT), "Enable inheritance");
    BOOL ok = CreateProcessW(exe, args.data(), nullptr, nullptr, TRUE, 0,
                             nullptr, nullptr, &info, &process);
    DWORD code = GetLastError();
    if (ok) { child.value = process.hProcess; CloseHandle(process.hThread); }
    require(SetHandleInformation(end, HANDLE_FLAG_INHERIT, 0), "Disable inheritance");
    if (!ok) { SetLastError(code); require(false, "CreateProcess"); }
}

bool equalFiles() {
    std::ifstream src("input.txt", std::ios::binary), dst("copy.bin", std::ios::binary);
    using It = std::istreambuf_iterator<char>;
    return src && dst && std::equal(It(src), It(), It(dst), It());
}

void parent() {
    // Уникальное имя исключает попадание сообщения в соседний запуск.
    const std::wstring slotName = L"\\\\.\\mailslot\\PM01_" + std::to_wstring(GetCurrentProcessId());
    Handle slot(CreateMailslotW(slotName.c_str(), 8, 3000, nullptr));
    require(slot.value != INVALID_HANDLE_VALUE, "CreateMailslot");
    Handle in, out, consumer, producer;
    require(CreatePipe(&in.value, &out.value, nullptr, 0), "CreatePipe");
    try {
        start(consumer, L"read", in.value, slotName);
        in.close();
        start(producer, L"write", out.value, slotName);
        out.close(); // Иначе читатель не увидит конец потока.
    } catch (...) {
        in.close(); out.close();
        if (consumer.value) WaitForSingleObject(consumer.value, 3000);
        if (producer.value) WaitForSingleObject(producer.value, 3000);
        throw;
    }
    HANDLE children[] = {consumer.value, producer.value};
    require(WaitForMultipleObjects(2, children, TRUE, INFINITE) == WAIT_OBJECT_0, "Wait for children");
    for (HANDLE child : children) {
        DWORD result = 0;
        require(GetExitCodeProcess(child, &result), "GetExitCodeProcess");
        if (result) throw std::runtime_error("Child process failed. Check input.txt and output permissions.");
    }
    unsigned long long bytes = 0;
    DWORD got = 0;
    require(ReadFile(slot.value, &bytes, sizeof bytes, &got, nullptr) && got == sizeof bytes, "Read status");
    if (!equalFiles()) throw std::runtime_error("Files differ");
    std::cout << "Mailslot: " << bytes << " bytes. input.txt == copy.bin. OK\n";
}

int wmain(int argc, wchar_t** argv) {
    try {
        if (argc == 1) parent();
        else if (argc == 4) {
            HANDLE end = reinterpret_cast<HANDLE>(static_cast<uintptr_t>(std::stoull(argv[2])));
            if (std::wstring(argv[1]) == L"read") reader(end, argv[3]);
            else if (std::wstring(argv[1]) == L"write") writer(end);
            else return 2;
        } else return 2;
        return 0;
    } catch (const std::exception& e) {
        std::cerr << e.what() << '\n';
        return 1;
    }
}
