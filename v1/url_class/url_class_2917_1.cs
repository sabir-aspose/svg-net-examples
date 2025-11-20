using System;
using Aspose.Svg;          // Url class lives here
using Aspose.Svg.Net;      // UrlResolver class lives here

class UrlDemo
{
    static void Main()
    {
        // 1. Create a URL from an absolute string
        Url absolute = new Url("https://example.com/docs/index.html?lang=en#section2");

        // 2. Inspect some parts
        Console.WriteLine($"Protocol : {absolute.Protocol}");
        Console.WriteLine($"Host     : {absolute.Host}");
        Console.WriteLine($"Pathname : {absolute.Pathname}");
        Console.WriteLine($"Hash     : {absolute.Hash}");
        Console.WriteLine($"Origin   : {absolute.Origin}");

        // 3. Change the pathname and hash
        absolute.Pathname = "/docs/tutorial.html";
        absolute.Hash = "chapter5";

        // 4. Get the updated serialized URL
        Console.WriteLine($"Updated Href : {absolute.Href}");

        // 5. Resolve a relative URL against the base URL using UrlResolver
        UrlResolver resolver = new UrlResolver();
        Url resolved = resolver.Resolve(absolute.Href, "../images/logo.png");

        Console.WriteLine($"Resolved URL : {resolved.Href}");
    }
}
