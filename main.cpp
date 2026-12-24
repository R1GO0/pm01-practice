#define NOMINMAX
#include <windows.h>
#include <algorithm>
#include <iostream>
#include <string>
#include <vector>

// Для файла может быть установлено несколько флагов сразу.
std::wstring attributes(DWORD flags) {
    std::vector<std::wstring> values;
    if (flags & FILE_ATTRIBUTE_READONLY) values.push_back(L"только чтение");
    if (flags & FILE_ATTRIBUTE_HIDDEN) values.push_back(L"скрытый");
    if (flags & FILE_ATTRIBUTE_SYSTEM) values.push_back(L"системный");
    if (flags & FILE_ATTRIBUTE_ARCHIVE) values.push_back(L"архивный");
    if (flags & FILE_ATTRIBUTE_COMPRESSED) values.push_back(L"сжатый");
    if (flags & FILE_ATTRIBUTE_ENCRYPTED) values.push_back(L"зашифрованный");
    if (flags & FILE_ATTRIBUTE_TEMPORARY) values.push_back(L"временный");
    if (flags & FILE_ATTRIBUTE_NORMAL) values.push_back(L"обычный");
    std::wstring result;
    for (const auto& value : values) {
        if (!result.empty()) result += L", ";
        result += value;
    }
    return result.empty() ? L"код " + std::to_wstring(flags) : result;
}

void printLine(HANDLE out, const std::wstring& line) {
    DWORD written;
    DWORD mode;
    if (GetConsoleMode(out, &mode)) {
        WriteConsoleW(out, line.c_str(), static_cast<DWORD>(line.size()), &written, nullptr);
    } else {
        const int n = WideCharToMultiByte(CP_UTF8, 0, line.c_str(), -1, nullptr, 0, nullptr, nullptr);
        std::string bytes(n, '\0');
        WideCharToMultiByte(CP_UTF8, 0, line.c_str(), -1, bytes.data(), n, nullptr, nullptr);
        std::cout << bytes.c_str();
    }
}

int main() {
    HANDLE out = GetStdHandle(STD_OUTPUT_HANDLE);
    printLine(out, L"Имя файла в текущей папке: ");
    char filename[80]{};
    HANDLE in = GetStdHandle(STD_INPUT_HANDLE);
    DWORD mode;
    if (GetConsoleMode(in, &mode)) {
        // Читаем кириллицу через Unicode, не меняя кодовую страницу консоли.
        wchar_t buffer[82]{};
        DWORD length = 0;
        if (ReadConsoleW(in, buffer, 81, &length, nullptr)) {
            std::wstring line(buffer, length);
            line = line.substr(0, line.find_first_of(L"\r\n"));
            if (!WideCharToMultiByte(CP_UTF8, 0, line.c_str(), -1, filename, 80, nullptr, nullptr))
                filename[0] = 0;
        }
    } else if (!std::cin.getline(filename, sizeof filename)) {
        filename[0] = 0;
    }
    if (!filename[0]) {
        printLine(out, L"Нужно от 1 до 79 байт UTF-8.\n");
        return 2;
    }
    wchar_t name[80]{};
    if (!MultiByteToWideChar(CP_UTF8, MB_ERR_INVALID_CHARS, filename, -1, name, 80)
        || std::wstring(name).find_first_of(L"\\/:*?") != std::wstring::npos) {
        printLine(out, L"Введите только имя файла без пути и маски.\n");
        return 2;
    }
    WIN32_FILE_ATTRIBUTE_DATA data{};
    if (!GetFileAttributesExW(name, GetFileExInfoStandard, &data)
        || (data.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY)) {
        printLine(out, L"File not found!\n");
        return 1;
    }
    ULARGE_INTEGER size{};
    size.HighPart = data.nFileSizeHigh;
    size.LowPart = data.nFileSizeLow;
    std::wstring lines[] = { L"Размер: " + std::to_wstring(size.QuadPart) + L" байт",
                             L"Атрибуты: " + attributes(data.dwFileAttributes) };
    CONSOLE_SCREEN_BUFFER_INFO info{};
    const bool console = GetConsoleScreenBufferInfo(out, &info) != 0;
    const auto& w = info.srWindow;
    if (console) SetConsoleTextAttribute(out, FOREGROUND_GREEN | FOREGROUND_INTENSITY);
    int y = (w.Top + w.Bottom) / 2;
    for (const auto& line : lines) {
        if (console) {
            int dx = (w.Right - w.Left + 1 - static_cast<int>(line.size())) / 2;
            SetConsoleCursorPosition(out, {static_cast<SHORT>(w.Left + std::max(0, dx)), static_cast<SHORT>(y++)});
        }
        printLine(out, line + L"\n");
    }
    if (console) SetConsoleTextAttribute(out, info.wAttributes);
    return 0;
}
