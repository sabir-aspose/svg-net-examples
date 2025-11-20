using System;
using Aspose.Svg;          // Url class
using Aspose.Svg.Net;      // UrlResolver class

class Program
{
    static void Main()
    {
        // 1️⃣ Create a URL from a full string
        Url absolute = new Url("https://example.com/docs/index.html#section1");

        // 2️⃣ Inspect / change individual components
        Console.WriteLine($"Protocol : {absolute.Protocol}");   // https
        Console.WriteLine($"Host     : {absolute.Host}");       // example.com
        Console.WriteLine($"Pathname : {absolute.Pathname}");   // /docs/index.html
        Console.WriteLine($"Hash     : {absolute.Hash}");       // #section1

        // Change the hash part
        absolute.Hash = "#new-section";
        Console.WriteLine($"Updated Href : {absolute.Href}");

        // 3️⃣ Resolve a relative URL against the base URL
        UrlResolver resolver = new UrlResolver();
        Url resolved = resolver.Resolve(absolute.Href, "images/logo.svg");

        Console.WriteLine($"Resolved URL : {resolved.Href}");
        // Output: https://example.com/docs/images/logo.svg
    }
}
