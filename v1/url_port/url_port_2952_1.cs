using System;
using Aspose.Svg;               // Aspose.Svg namespace
using Aspose.Svg.Net;           // for UrlResolver (optional)

class Program
{
    static void Main()
    {
        // 1. Create a URL object from a full address
        Url url = new Url("https://example.com:443/path/file.svg");

        // 2. Read the current port
        Console.WriteLine($"Original port: {url.Port}");   // -> 443

        // 3. Change the port to a custom value
        url.Port = "8080";

        // 4. Verify the change
        Console.WriteLine($"Modified URL: {url}");         // https://example.com:8080/path/file.svg
        Console.WriteLine($"New port: {url.Port}");       // -> 8080

        // 5. Remove the port completely
        url.Port = string.Empty;
        Console.WriteLine($"Port removed: {url}");        // https://example.com/path/file.svg
    }
}
