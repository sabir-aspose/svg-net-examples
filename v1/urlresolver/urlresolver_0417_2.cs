using System;
using Aspose.Svg;          // Url class
using Aspose.Svg.Net;      // UrlResolver class

class Program
{
    static void Main()
    {
        // 1. Create the resolver (default ctor)
        var resolver = new UrlResolver();

        // 2. Define a base URI (e.g. the location of an SVG file)
        string baseUri = "https://example.com/images/logo.svg";

        // 3. Define a relative reference used inside the SVG
        string relativeUri = "../icons/icon.svg";

        // 4. Resolve to an absolute URL
        Url absoluteUrl = resolver.Resolve(baseUri, relativeUri);

        // 5. Show the result (any Url property can be inspected)
        Console.WriteLine("Absolute URL: " + absoluteUrl);
        Console.WriteLine("Protocol: " + absoluteUrl.Protocol);
        Console.WriteLine("Host: " + absoluteUrl.Host);
        Console.WriteLine("Hash: " + absoluteUrl.Hash);
    }
}
