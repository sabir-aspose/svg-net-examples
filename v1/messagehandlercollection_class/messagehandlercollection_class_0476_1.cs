using System;
using Aspose.Svg.Net;                 // MessageHandler, MessageHandlerCollection
using Aspose.Svg.Net.MessageHandlers; // built‑in handlers

class Program
{
    static void Main()
    {
        // 1. Create the collection that will hold handlers
        MessageHandlerCollection handlers = new MessageHandlerCollection();

        // 2. Add a built‑in handler (http: protocol) – you can add any
        //    class that derives from MessageHandler.
        handlers.Add(new HttpProtocolMessageHandler());

        // 3. (Optional) Add a custom handler – see the comment below.
        // handlers.Add(new MyCustomHandler());

        // 4. Show what is inside the collection
        Console.WriteLine($"Number of handlers registered: {handlers.Count}");
        foreach (var h in handlers)
        {
            Console.WriteLine($"- Handler type: {h.GetType().Name}");
        }
    }
}

/* Example of a custom handler (not required for the minimal demo):
public class MyCustomHandler : MessageHandler
{
    public override void Invoke(INetworkOperationContext context)
    {
        // custom processing logic here
    }
}
*/
