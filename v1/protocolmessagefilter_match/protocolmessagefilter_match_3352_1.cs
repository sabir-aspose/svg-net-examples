using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageFilters;
using Aspose.Svg.Net.MessageHandlers;

namespace AsposeSvgDemo
{
    // 1️⃣ A handler that logs only HTTP/HTTPS requests
    public class LoggingHandler : MessageHandler
    {
        // The filter we will use inside the handler
        private readonly ProtocolMessageFilter _httpFilter =
            new ProtocolMessageFilter("http", "https");

        // Called by Aspose.SVG for every network operation
        public override void Invoke(INetworkOperationContext context)
        {
            // 2️⃣ Use the filter to decide whether to act on this request
            if (_httpFilter.Match(context))
            {
                // The request uses one of the allowed protocols → log it
                Console.WriteLine($"[LOG] Loading resource: {context.RequestUri}");
            }

            // Let the default processing continue (if any)
            // base.Invoke(context);   // not required – MessageHandler has no base logic
        }
    }

    class Program
    {
        static void Main()
        {
            // Load an SVG that references external images or fonts
            var doc = new SvgDocument("sample.svg");

            // 3️⃣ Register the custom handler (registration API is not shown in the extracted docs)
            // doc.NetworkHandlers.Add(new LoggingHandler());

            // Render or otherwise process the document
            // doc.RenderToBitmap("output.png");
        }
    }
}
