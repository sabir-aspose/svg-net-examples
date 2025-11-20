using System;
using System.Collections.Generic;
using Aspose.Svg.Net;          // Aspose.SVG for .NET namespace

class Program
{
    static void Main()
    {
        // Use the built‑in static property for the GET method
        HttpMethod getMethod = HttpMethod.Get;

        // Or create a custom method instance
        HttpMethod custom = new HttpMethod("PATCH");

        // Obtain hash codes
        int getHash   = getMethod.GetHashCode();
        int patchHash = custom.GetHashCode();

        Console.WriteLine($"Hash for HttpMethod.Get   : {getHash}");
        Console.WriteLine($"Hash for custom \"PATCH\" : {patchHash}");

        // Example: store HttpMethod objects in a hash‑based collection
        var methodSet = new HashSet<HttpMethod>();
        methodSet.Add(getMethod);
        methodSet.Add(custom);

        Console.WriteLine($"Set contains GET?  {methodSet.Contains(HttpMethod.Get)}");
        Console.WriteLine($"Set contains PATCH? {methodSet.Contains(custom)}");
    }
}
