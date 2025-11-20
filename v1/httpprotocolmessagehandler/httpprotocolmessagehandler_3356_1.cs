using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Net.MessageFilters;
using Aspose.Svg.Services;

class MyHttpHandler : HttpProtocolMessageHandler
{
    // Optional: limit the handler to specific URLs
    public MyHttpHandler()
    {
        // Handle only resources that match the pattern below
        Filters.Add(new ProtocolMessageFilter("http://example.com/*"));
    }

    // This method is called for every HTTP operation that passes the filter
    public override void Invoke(INetworkOperationContext context)
    {
        // Example: write the HTTP method and request URI to the console
        Console.WriteLine($"HTTP {context.RequestMessage.Method} -> {context.RequestMessage.Uri}");
        // No need to call a base implementation – the default handling continues automatically
    }
}

class Program
{
    static void Main()
    {
        // Obtain an SVG network service (implementation supplied by Aspose.SVG)
        INetworkService network = /* your INetworkService instance */ null;

        // Register the custom HTTP handler
        network.MessageHandlers.Add(new MyHttpHandler());

        // From this point on, any SVG loaded from an http:// URL will pass through MyHttpHandler
        // Example loading (the actual load call is outside the scope of the documented API):
        // var document = new SVGDocument(network, new Uri("http://example.com/sample.svg"));
    }
}
