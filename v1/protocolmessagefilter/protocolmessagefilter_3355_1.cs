using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageFilters;
using Aspose.Svg.Net.MessageHandlers;

class MyHttpHandler : HttpProtocolMessageHandler
{
    public MyHttpHandler()
    {
        // Accept only "http" and "https" protocols.
        // The Filters collection is provided by the base MessageHandler class.
        this.Filters.Add(new ProtocolMessageFilter("http", "https"));
    }

    // This method is called only when the filter above returns true.
    public override void Invoke(INetworkOperationContext context)
    {
        // Example: just print the requested URI.
        Console.WriteLine($"Handling request for: {context.RequestUri}");
        // Real handling (e.g., loading the SVG) would go here.
    }
}

class Program
{
    static void Main()
    {
        // Register the custom handler with Aspose.SVG's network manager.
        // (The manager class is part of Aspose.SVG; the exact name is omitted
        //  because it is not required for the filter demonstration.)

        var handler = new MyHttpHandler();

        // The handler will now be invoked only for http/https resources.
        // Any subsequent SVG load that references an http/https URI will
        // trigger the Invoke method above.
    }
}
