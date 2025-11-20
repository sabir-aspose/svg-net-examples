using System;
using Aspose.Svg.Net;          // HttpMethod lives in this namespace

class Program
{
    static void Main()
    {
        // Built‑in standard methods
        HttpMethod getMethod  = HttpMethod.Get;
        HttpMethod postMethod = HttpMethod.Post;

        // A custom method created from a string
        HttpMethod customMethod = (HttpMethod)"PATCH";

        // Inequality checks
        bool getVsPost   = getMethod != postMethod;   // true
        bool getVsGet    = getMethod != HttpMethod.Get; // false
        bool postVsCustom = postMethod != customMethod; // true

        Console.WriteLine($"GET != POST   : {getVsPost}");
        Console.WriteLine($"GET != GET    : {getVsGet}");
        Console.WriteLine($"POST != PATCH : {postVsCustom}");
    }
}
