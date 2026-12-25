#define NOMINMAX
#include <windows.h>
#include <fstream>
#include <iostream>
#include <string>
#include <vector>
#include <utility>
#include <filesystem>

struct Frame {
    int id = 0, width = 0, height = 0;
    std::vector<int> pixels;
};

// Один производитель и один потребитель на каждом участке.
struct Channel {
    Frame frame;
    HANDLE empty = CreateSemaphore(nullptr, 1, 1, nullptr);
    HANDLE ready = CreateSemaphore(nullptr, 0, 1, nullptr);
    CRITICAL_SECTION lock;

    Channel() { InitializeCriticalSection(&lock); }
    ~Channel() {
        DeleteCriticalSection(&lock);
        if (empty) CloseHandle(empty);
        if (ready) CloseHandle(ready);
    }
    void send(Frame f) {
        WaitForSingleObject(empty, INFINITE);
        EnterCriticalSection(&lock);
        frame = std::move(f);
        LeaveCriticalSection(&lock);
        ReleaseSemaphore(ready, 1, nullptr);
    }
    Frame receive() {
        WaitForSingleObject(ready, INFINITE);
        EnterCriticalSection(&lock);
        Frame f = std::move(frame);
        LeaveCriticalSection(&lock);
        ReleaseSemaphore(empty, 1, nullptr);
        return f;
    }
};

Channel raw, filtered;
bool readOK = true, saveOK = true;

DWORD WINAPI readFrames(void*) {
    for (int i = 1; i <= 3; ++i) {
        Frame f;
        f.id = i;
        std::ifstream in("input/frame" + std::to_string(i) + ".pgm");
        std::string type;
        int maximum;
        if (!(in >> type >> f.width >> f.height >> maximum) || type != "P2" ||
            maximum != 255 || f.width <= 0 || f.height <= 0 ||
            f.width > 4096 || f.height > 4096) {
            readOK = false;
            break;
        }
        f.pixels.resize(f.width * f.height);
        for (int& value : f.pixels) {
            if (!(in >> value) || value < 0 || value > 255) {
                readOK = false;
                break;
            }
        }
        if (!readOK) break;
        raw.send(std::move(f));
    }
    raw.send(Frame{}); // id = 0 означает конец потока.
    return 0;
}

DWORD WINAPI applyFilters(void*) {
    while (true) {
        Frame f = raw.receive();
        if (f.id == 0) break;
        for (int& value : f.pixels) {
            value = 255 - value;             // Негатив
            value = value >= 128 ? 255 : 0;  // Пороговый фильтр
        }
        filtered.send(std::move(f));
    }
    filtered.send(Frame{});
    return 0;
}

DWORD WINAPI saveFrames(void*) {
    while (true) {
        Frame f = filtered.receive();
        if (f.id == 0) break;
        std::ofstream out("output/frame" + std::to_string(f.id) + ".pgm");
        out << "P2\n" << f.width << ' ' << f.height << "\n255\n";
        int column = 0;
        for (int value : f.pixels)
            out << value << (++column % f.width == 0 ? '\n' : ' ');
        out.close();
        if (!out) saveOK = false;
        else std::cout << "Saved frame " << f.id << '\n';
    }
    return 0;
}

int main() {
    std::error_code error;
    std::filesystem::create_directories("output", error);
    if (error || !raw.empty || !raw.ready || !filtered.empty || !filtered.ready) return 1;
    // Начинаем с потребителя, чтобы при сбое запуска передать сигнал конца.
    HANDLE threads[3] = {};
    LPTHREAD_START_ROUTINE jobs[] = {saveFrames, applyFilters, readFrames};
    DWORD count = 0;
    for (; count < 3; ++count) {
        threads[count] = CreateThread(nullptr, 0, jobs[count], nullptr, 0, nullptr);
        if (!threads[count]) break;
    }
    if (count == 1) filtered.send(Frame{});
    if (count == 2) raw.send(Frame{});
    if (count) WaitForMultipleObjects(count, threads, TRUE, INFINITE);
    for (DWORD i = 0; i < count; ++i) CloseHandle(threads[i]);
    if (count != 3 || !readOK || !saveOK) {
        std::cerr << "Check threads, input/*.pgm and output folder.\n";
        return 2;
    }
    return 0;
}
