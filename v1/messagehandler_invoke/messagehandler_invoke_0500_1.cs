using System;
using Aspose.Svg.Net;                 // core networking types
using Aspose.Svg.Net.MessageHandlers; // MessageHandler base class

// 1. Create a custom handler
public class LoggingHandler : MessageHandler
{
    // The engine will call this for every request that reaches the handler
    public override void Invoke(INetworkOperationContext context)
    {
        // Simple demonstration – write the requested URI to the console
        Console.WriteLine($"[LoggingHandler] Request URI: {context.RequestMessage.Uri}");
        // You could also modify the request or set a custom response here
    }
}

// 2. Wire the handler into a network service (pseudo‑code – the concrete
//    service type is not shown in the documentation, but any INetworkService
//    implementation exposes a MessageHandlers collection).
public class Demo
{
    public static void Main()
    {
        // Assume we have a network service instance (e.g., SvgNetworkService)
        INetworkService networkService = /* obtain service instance */ null;

        // Add our custom handler to the pipeline
        networkService.MessageHandlers.Add(new LoggingHandler());

        // Build a request (simplified – only the URI is required for the demo)
        var request = new RequestMessage
        {
            Uri = new Uri("http://example.com/sample.svg")
        };

        // Send the request – the network engine will invoke LoggingHandler.Invoke
        ResponseMessage response = networkService.Network.Send(request);

        Console.WriteLine($"Response status: {response.StatusCode}");
    }
}
