using System;
using System.Collections.ObjectModel;
using Aspose.Svg;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Net.MessageFilters;

class Program
{
    static void Main()
    {
        // Create a handler for the "http:" protocol
        var httpHandler = new HttpProtocolMessageHandler();

        // Add a filter that accepts only the "http" protocol
        httpHandler.Filters.Add(new ProtocolMessageFilter("http"));

        // Show the filters attached to the handler
        Console.WriteLine("Filters attached to HttpProtocolMessageHandler:");
        foreach (MessageFilter f in httpHandler.Filters)
        {
            Console.WriteLine($"- {f.GetType().Name}");
        }

        // (Optional) you could now invoke the handler with a context,
        // the handler will be called only if the filters match.
    }
}
