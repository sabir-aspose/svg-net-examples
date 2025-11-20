using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Net.Services;

namespace SvgFileHandlerDemo
{
    // 1️⃣ Custom handler that logs the accessed file path
    public class LoggingFileProtocolHandler : FileProtocolMessageHandler
    {
        // The networking stack will call this for every file: request
        public override void Invoke(INetworkOperationContext context)
        {
            // The context gives access to the request URL
            var requestUrl = context.Request.Url;               // e.g. "file:///C:/Images/logo.svg"
            Console.WriteLine($"[FileProtocol] Loading: {requestUrl}");

            // Let the default file‑protocol processing continue.
            // (If you wanted to replace the default behaviour you could set
            //  context.Response manually here.)
        }
    }

    class Program
    {
        static void Main()
        {
            // 2️⃣ Obtain the default network service used by Aspose.SVG
            INetworkService network = SvgNetworkService.Default;

            // 3️⃣ Add our custom handler to the service’s collection
            network.MessageHandlers.Add(new LoggingFileProtocolHandler());

            // 4️⃣ Load an SVG using a file: URI – our handler will be invoked
            var svgDoc = new SVGDocument();
            svgDoc.Load("file:///C:/Images/logo.svg");   // path to an existing SVG file

            // (Optional) render or manipulate the document …
            Console.WriteLine("SVG loaded successfully.");
        }
    }
}
