using System;
using Aspose.Svg;          // Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // Create a Url instance and set its components
        Url url = new Url
        {
            Protocol = "https",          // scheme
            Hostname = "example.com",    // host name
            Port     = 8443              // optional port
        };

        // The Origin property combines protocol, host and port
        string origin = url.Origin;   // "https://example.com:8443"

        Console.WriteLine($"Full URL: {url.Protocol}://{url.Hostname}:{url.Port}");
        Console.WriteLine($"Origin   : {origin}");
    }
}
