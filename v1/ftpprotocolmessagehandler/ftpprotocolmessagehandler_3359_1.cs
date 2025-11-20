using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Net.MessageHandlers;   // for INetworkOperationContext

// 1. Create a custom handler that simply logs the FTP request.
public class LoggingFtpHandler : FtpProtocolMessageHandler
{
    // The Filters collection is read‑only; we just expose it here for completeness.
    public void ShowFilters()
    {
        foreach (var f in Filters)
            Console.WriteLine($"Filter: {f}");
    }

    // The core of the handler – called for every ftp: request.
    public override void Invoke(INetworkOperationContext context)
    {
        // Log the requested URI
        Console.WriteLine($"FTP request: {context.RequestUri}");

        // Let the default processing continue (no custom response).
        // If you wanted to supply your own stream you could set:
        // context.ResponseStream = myStream;
    }
}

class Program
{
    static void Main()
    {
        // 2. Register the custom handler with the global network manager.
        // (Aspose.SVG uses a singleton NetworkOperationManager.)
        NetworkOperationManager.Instance.RegisterHandler(new LoggingFtpHandler());

        // 3. Load an SVG that contains an ftp: reference.
        // (Replace the path with a real SVG that uses ftp://… resources.)
        var doc = new SvgDocument("ftp://example.com/sample.svg");

        // 4. Render or otherwise work with the document.
        Console.WriteLine("SVG loaded successfully.");
    }
}
