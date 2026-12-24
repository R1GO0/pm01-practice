#define NOMINMAX
#include <array>
#include <algorithm>
#include <thread>
#include <mutex>
#include <iostream>
int main() {
    constexpr int n=5;
    std::array<std::mutex,n> forks;
    std::array<int,n> meals{};
    std::array<std::thread,n> people;
    for(int id=0;id<n;++id) {
        people[id]=std::thread([&,id] {
            int left=id, right=(id+1)%n;
            // Единый порядок исключает цикл ожидания, в том числе у пятого философа.
            for(int i=0;i<100;++i) {
                std::lock_guard<std::mutex> first(forks[std::min(left,right)]);
                std::lock_guard<std::mutex> second(forks[std::max(left,right)]);
                ++meals[id];
            }
        });
    }
    for(auto& person:people) person.join();
    for(int count:meals) {
        std::cout<<count<<" ";
        if(count!=100) return 1;
    }
    std::cout<<"\n";
}
