using System;
using Aspose.Svg.Net;               // core SVG types
using Aspose.Svg.Net.MessageHandlers; // built‑in handlers
using Aspose.Svg.Net.Services;      // INetworkService (if needed)

class Program
{
    static void Main()
    {
        // 1. Create a collection that will hold message handlers
        MessageHandlerCollection handlers = new MessageHandlerCollection();

        // 2. Add built‑in handlers (HTTP and file protocols)
        handlers.Add(new HttpProtocolMessageHandler());
        handlers.Add(new FileProtocolMessageHandler());

        // 3. (Optional) Show what handlers are registered
        Console.WriteLine("Registered message handlers:");
        foreach (var h in handlers)
            Console.WriteLine($"- {h.GetType().Name}");

        // 4. Example of using the collection with a network service:
        //    (Assuming you have a concrete INetworkService implementation)
        // INetworkService network = new NetworkService(); // not shown in docs
        // network.MessageHandlers = handlers;
        // network.Load("http://example.com/sample.svg");
    }
}
