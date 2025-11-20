using System;
using Aspose.Svg;          // Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // 1. Create a Url object from an absolute URI
        Url originalUrl = new Url("https://example.com:8080/images/logo.svg?ver=1#section");

        // 2. Read the current host
        Console.WriteLine($"Original host: {originalUrl.Host}");   // → example.com

        // 3. Change the host to a different domain
        originalUrl.Host = "cdn.mycompany.net";

        // 4. The other parts (protocol, port, pathname, etc.) stay unchanged
        Console.WriteLine($"Modified URL: {originalUrl.Href}");
        // → https://cdn.mycompany.net:8080/images/logo.svg?ver=1#section
    }
}
