using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Services;          // contains INetworkService

// 1️⃣ Custom handler – logs the request URL
public class LoggingMessageHandler : MessageHandler
{
    // The Filters property is inherited; we do not need any filter for this demo.
    public override void Invoke(INetworkOperationContext context)
    {
        // The context gives access to the request URL.
        // (The exact members of INetworkOperationContext are not shown in the docs,
        //  but the object is passed to the handler, so we can at least demonstrate the call.)
        Console.WriteLine($"[Logging] Request URL: {context.RequestUri}");
        // No modification – just let the pipeline continue.
    }
}

class Program
{
    static void Main()
    {
        // 2️⃣ Obtain the default network service (the concrete type is not shown,
        //    but any INetworkService implementation works the same way.)
        INetworkService networkService = SvgDocument.DefaultNetworkService;

        // 3️⃣ Add our custom handler to the pipeline
        networkService.MessageHandlers.Add(new LoggingMessageHandler());

        // 4️⃣ Load an SVG that references an external image (or any other resource)
        //    The network service will invoke the handlers (including our logger).
        var svg = new SvgDocument(networkService);
        svg.Load("sample-with-external-image.svg");

        // 5️⃣ Render or otherwise work with the document...
        Console.WriteLine("SVG loaded successfully.");
    }
}
