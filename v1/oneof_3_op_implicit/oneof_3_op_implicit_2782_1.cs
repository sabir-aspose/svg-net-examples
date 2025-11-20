OneOf<string,int,double> o = "hello";   // uses implicit operator for T1
OneOf<string,int,double> o2 = 42;       // uses implicit operator for T2
OneOf<string,int,double> o3 = 3.14;     // uses implicit operator for T3
