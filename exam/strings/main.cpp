#include <iostream>
#include <algorithm>
#include <string>
#include <cwctype>
#include <clocale>
#include <io.h>
#include <fcntl.h>

// Общий алгоритм для char (пример ASCII) и wchar_t (кириллица в Windows).
template<class Char>
std::basic_string<Char> escapeQuotes(const std::basic_string<Char>& s) {
    std::basic_string<Char> result;
    for (Char c : s) {
        if (c == '"') result += '\\';
        result += c;
    }
    return result;
}

int main() {
    std::setlocale(LC_CTYPE,"Russian");
    _setmode(_fileno(stdin),_O_U16TEXT);
    _setmode(_fileno(stdout),_O_U16TEXT);
    std::wstring s;
    std::wcout << L"Введите строку: ";
    if (!std::getline(std::wcin,s)) return 1;
    auto first = std::find_if_not(s.begin(),s.end(),[](wchar_t c){ return iswspace(c)!=0; });
    std::wstring trimmed(first,s.end()), clean, upper;
    bool inWord=false;
    int count=0;
    for (wchar_t c : trimmed) {
        if (iswspace(c)) inWord=false;
        else {
            if (!inWord) ++count;
            inWord=true;
            clean+=static_cast<wchar_t>(towlower(c));
        }
        upper+=static_cast<wchar_t>(towupper(c));
    }
    auto last = trimmed.rfind(L'а'); // строчная русская буква
    bool palindrome = !clean.empty() && std::equal(clean.begin(),clean.end(),clean.rbegin());
    std::wcout << L"\nБез начальных пробелов: " << trimmed
        << L"\nКавычки: " << escapeQuotes(trimmed) << L"\nВерхний регистр: " << upper
        << L"\nСлов: " << count << L"\nПоследняя а: "
        << (last == std::wstring::npos ? L"нет" : std::to_wstring(last))
        << L"\nПалиндром: " << (palindrome? L"да" : L"нет") << L"\n";
    return escapeQuotes(std::string("a\"b"))=="a\\\"b" ? 0 : 1;
}
