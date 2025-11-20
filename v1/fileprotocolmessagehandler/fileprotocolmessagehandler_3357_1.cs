using System;
using Aspose.Svg;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Services;

class MyFileHandler : FileProtocolMessageHandler
{
    // Called for every "file:" request
    public override void Invoke(INetworkOperationContext context)
    {
        // The context gives you access to the request URI and the response stream.
        Console.WriteLine($"[FileHandler] Loading: {context.Request.Uri}");

        // Let the default processing continue (do not cancel the operation)
        // – the base class does not implement anything, so we simply return.
    }
}

class Program
{
    static void Main()
    {
        // Create a network service (the object that performs the request)
        INetworkService network = new NetworkService();

        // Register our custom handler – it will be called for every file: request
        network.MessageHandlers.Add(new MyFileHandler());

        // Load an SVG from the local file system using the network service
        var svgDoc = new SvgDocument();
        svgDoc.Load("file:///C:/Temp/example.svg", network);

        // Render or manipulate the document as usual
        Console.WriteLine("SVG loaded successfully.");
    }
}
