#include <mutex>
#include <thread>
#include <iostream>

int main() {
    // Деньги хранятся в копейках. Начальный баланс — 1000 рублей.
    long long balance=100000;
    std::mutex guard;
    auto change=[&](int delta) {
        for(int n=0;n<100;n++) {
            std::lock_guard<std::mutex> lock(guard);
            if(balance+delta>=0) balance+=delta;
        }
    };
    std::thread deposit(change,500);
    std::thread withdraw(change,-300);
    deposit.join();
    withdraw.join();
    // Проценты начисляем только после всех переводов, чтобы порядок был определён.
    std::thread interest([&]{
        std::lock_guard<std::mutex> lock(guard);
        balance+=balance*5/100;
    });
    interest.join();
    std::cout<<"Balance (kopecks) = "<<balance<<"\n";
    return balance==126000?0:1;
}
