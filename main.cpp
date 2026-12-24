#include <iostream>
#include <cmath>
#include <numeric>
#include <thread>
#include <array>

int main() {
    constexpr int steps=100000, count=4;
    std::array<double,count> partial{};
    std::array<std::thread,count> workers;
    for(int i=0;i<count;++i) {
        workers[i]=std::thread([&,i]{
            // Метод средних прямоугольников, интеграл x² от 0 до 1.
            double sum=0;
            for(int k=steps*i/count;k<steps*(i+1)/count;++k) {
                double x=(k+0.5)/steps;
                sum+=x*x/steps;
            }
            partial[i]=sum;
        });
    }
    for(auto& job:workers) job.join();
    double answer=std::accumulate(partial.begin(),partial.end(),0.0);
    std::cout.precision(12);
    std::cout<<"Integral = "<<answer<<"\n";
    return std::abs(answer-1.0/3)<1e-8?0:1;
}
