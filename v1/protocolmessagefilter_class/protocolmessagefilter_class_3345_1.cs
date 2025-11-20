using System;
using Aspose.Svg;                     // core Aspose.SVG namespace
using Aspose.Svg.Net.MessageFilters; // ProtocolMessageFilter
using Aspose.Svg.Net.MessageHandlers; // HttpProtocolMessageHandler
using Aspose.Svg.Net;                 // INetworkOperationContext (interface)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a filter that accepts only http and https URLs
        var protocolFilter = new ProtocolMessageFilter("http", "https");

        // 2️⃣ Create a handler for the http: protocol
        var httpHandler = new HttpProtocolMessageHandler();

        // 3️⃣ Attach the filter to the handler (Filters is a collection)
        httpHandler.Filters.Add(protocolFilter);

        // 4️⃣ (Illustrative) Suppose we have a network context – here we just show the call
        INetworkOperationContext ctx = GetSomeNetworkContext(); // placeholder
        bool isAccepted = protocolFilter.Match(ctx);

        Console.WriteLine($"Message accepted by filter? {isAccepted}");
    }

    // Dummy placeholder – in real code you obtain an actual context from Aspose.SVG
    static INetworkOperationContext GetSomeNetworkContext() => null;
}
