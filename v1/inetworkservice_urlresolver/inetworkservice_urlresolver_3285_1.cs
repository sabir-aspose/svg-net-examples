using System;
using Aspose.Svg;                 // core Aspose.SVG types
using Aspose.Svg.Net;            // UrlResolver
using Aspose.Svg.Services;      // INetworkService

class Program
{
    static void Main()
    {
        // 1. Create a network service (concrete type is provided by Aspose.SVG)
        //    Here we use the default implementation returned by the factory.
        INetworkService network = SvgFactory.CreateNetworkService();

        // 2. Replace the default resolver with a custom one (optional)
        //    In this simple case we just keep the built‑in resolver.
        network.UrlResolver = new UrlResolver();

        // 3. Resolve a relative URL against a base URL
        string baseUri     = "https://example.com/assets/";
        string relativeUri = "images/logo.svg";

        // UrlResolver returns an Aspose.Svg.Url instance
        var absoluteUrl = network.UrlResolver.Resolve(baseUri, relativeUri);

        Console.WriteLine($"Base:     {baseUri}");
        Console.WriteLine($"Relative: {relativeUri}");
        Console.WriteLine($"Absolute: {absoluteUrl}");
    }
}
