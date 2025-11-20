using System;
using Aspose.Svg.Net;                     // INetworkOperationContext
using Aspose.Svg.Net.MessageHandlers;    // MessageHandler, MessageHandlerCollection

// 1. Derive from MessageHandler and override Invoke
public class LoggingMessageHandler : MessageHandler
{
    public override void Invoke(INetworkOperationContext context)
    {
        // The context gives you access to the request URI (and other details)
        Console.WriteLine($"[Logging] Request URI: {context.Request.Uri}");
        // You can also inspect/modify the request or provide a custom response here.
    }
}

// 2. Create a handler collection and add the custom handler
public static class Program
{
    public static void Main()
    {
        // Create a collection that will be used by the network service
        var handlers = new MessageHandlerCollection();
        handlers.Add(new LoggingMessageHandler());   // add our handler

        // The collection is normally assigned to an INetworkService implementation.
        // For illustration we just show the collection – Aspose.SVG will invoke
        // the handler automatically when loading SVGs that need external resources.
        Console.WriteLine("Custom MessageHandler collection prepared.");
    }
}
