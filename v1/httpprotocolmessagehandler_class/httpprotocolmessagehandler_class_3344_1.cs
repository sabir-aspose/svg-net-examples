using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;

namespace SvgDemo
{
    // 1️⃣ Create a custom handler that logs every HTTP request.
    public class LoggingHttpHandler : HttpProtocolMessageHandler
    {
        // The base class has a parameter‑less ctor – we just call it.
        public LoggingHttpHandler() : base() { }

        // 2️⃣ Override Invoke – this method is called for each HTTP operation.
        public override void Invoke(INetworkOperationContext context)
        {
            // The context gives access to the request message.
            var request = context.RequestMessage;

            // Log the requested URI (you could also inspect headers, method, etc.).
            Console.WriteLine($"[HttpHandler] Requesting: {request.Uri}");

            // Let the next handler (or the default processing) continue.
            context.InvokeNext();
        }
    }

    class Program
    {
        static void Main()
        {
            // 3️⃣ Register the custom handler with the Aspose.SVG network service.
            //    The service exposes a MessageHandlers collection (INetworkService.MessageHandlers).
            var networkService = new NetworkService();                 // provided by Aspose.SVG
            networkService.MessageHandlers.Add(new LoggingHttpHandler());

            // 4️⃣ Load an SVG that contains an external HTTP image or font.
            //    The network service will automatically use the handler above.
            var document = new SVGDocument("https://example.com/sample.svg", networkService);
            document.Save("output.svg");
        }
    }
}
