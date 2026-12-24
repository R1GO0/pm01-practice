#include <iostream>
#include <vector>
#include <array>
#include <numeric>
#include <thread>

int main() {
    int n;
    std::cout<<"Number of elements, then integers: ";
    if(!(std::cin>>n) || n<=0 || n>1000000) return 1;
    std::vector<int> data(n);
    for(int& value:data) if(!(std::cin>>value)) return 2;
    constexpr int parts=4;
    std::array<long long,parts> partial{};
    std::array<std::thread,parts> workers;
    for(int i=0;i<parts;++i){
        workers[i]=std::thread([&,i]{
            int from=n*i/parts, to=n*(i+1)/parts;
            partial[i]=std::accumulate(data.begin()+from,data.begin()+to,0LL);
        });
    }
    for(auto& worker:workers)worker.join();
    long long total=std::accumulate(partial.begin(),partial.end(),0LL);
    std::cout<<"Sum="<<total<<"\n";
    return total==std::accumulate(data.begin(),data.end(),0LL)?0:3;
}
