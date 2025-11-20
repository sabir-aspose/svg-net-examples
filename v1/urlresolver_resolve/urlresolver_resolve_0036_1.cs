using System;
using Aspose.Svg.Net;   // UrlResolver lives in Aspose.Svg.Net
using Aspose.Svg;       // Url class lives in Aspose.Svg

class Program
{
    static void Main()
    {
        // 1. Create the resolver (default constructor)
        var resolver = new UrlResolver();

        // 2. Define a base URI and a relative part
        string baseUri     = "https://example.com/docs/";
        string relativeUri = "images/logo.svg";

        // 3. Resolve to an absolute URI
        Url absoluteUrl = resolver.Resolve(baseUri, relativeUri);

        // 4. Show the result (Url overrides ToString to return the full URI)
        Console.WriteLine("Absolute URL: " + absoluteUrl);
    }
}
