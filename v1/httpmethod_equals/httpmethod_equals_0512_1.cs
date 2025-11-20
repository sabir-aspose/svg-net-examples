using System;
using Aspose.Svg.Net;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Built‑in static instances
        HttpMethod get1 = HttpMethod.Get;
        HttpMethod get2 = HttpMethod.Get;

        // Create a method from a string
        HttpMethod post = new HttpMethod("POST");

        // Compare using Equals(HttpMethod)
        bool areGetsEqual = get1.Equals(get2);   // true
        bool getVsPost   = get1.Equals(post);    // false

        Console.WriteLine($"GET == GET ? {areGetsEqual}");
        Console.WriteLine($"GET == POST ? {getVsPost}");
    }
}
