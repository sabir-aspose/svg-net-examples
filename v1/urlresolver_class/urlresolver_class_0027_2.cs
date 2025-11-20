using System;
using Aspose.Svg;          // Url class
using Aspose.Svg.Net;      // UrlResolver class

class Program
{
    static void Main()
    {
        // 1. Create the resolver
        var resolver = new UrlResolver();

        // 2. Define base and relative parts
        string baseUri     = "https://example.com/assets/";
        string relativeUri = "icons/logo.svg";

        // 3. Resolve to an absolute URL
        Url absoluteUrl = resolver.Resolve(baseUri, relativeUri);

        // 4. Show the result
        Console.WriteLine("Absolute URL: " + absoluteUrl.Href);
    }
}
