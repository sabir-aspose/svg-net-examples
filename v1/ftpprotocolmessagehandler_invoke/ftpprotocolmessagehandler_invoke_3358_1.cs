using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Net.Services;

class MyFtpHandler : FtpProtocolMessageHandler
{
    // This method is called for each ftp: request.
    public override void Invoke(INetworkOperationContext context)
    {
        // The context gives access to the request URI.
        Console.WriteLine($"FTP request: {context.Request.Uri}");

        // No custom processing – just let the default handler continue.
        // (If you wanted to supply your own response, you could set
        //  context.Response.Stream, StatusCode, etc. here.)
    }
}

class Program
{
    static void Main()
    {
        // Create a network service and attach the custom handler.
        INetworkService network = new NetworkService();
        network.MessageHandlers.Add(new MyFtpHandler());

        // Use the network service when loading an SVG that references an FTP resource.
        var loadOptions = new SvgLoadOptions { NetworkService = network };
        var document = new SVGDocument("ftp://example.com/sample.svg", loadOptions);

        // Render or otherwise work with the document...
        Console.WriteLine("SVG loaded successfully.");
    }
}
