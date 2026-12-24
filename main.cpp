#include <iostream>
#include <cmath>
#include <vector>

int main() {
    int n;
    std::cout << "Count, then numbers: ";
    if (!(std::cin>>n) || n<1 || n>1000000) { std::cerr<<"Invalid count\n"; return 1; }
    std::vector<double> a(n);
    double sum=0;
    for (double* p=a.data();p!=a.data()+n;++p) {
        if (!(std::cin>>*p) || !std::isfinite(*p)) { std::cerr<<"Invalid value\n"; return 2; }
        sum+=*p;
    }
    if (!std::isfinite(sum)) { std::cerr<<"Overflow\n"; return 3; }
    double mean=sum/n;
    std::cout<<"Sum="<<sum<<" Mean="<<mean;
    if (mean==0) { std::cout<<" Relative deviation undefined\n"; return 0; }
    int count=0;
    for (const double* p=a.data();p!=a.data()+n;++p)
        if (std::abs(*p-mean)>0.1*std::abs(mean)) ++count;
    std::cout<<" Count="<<count<<"\n";
}
