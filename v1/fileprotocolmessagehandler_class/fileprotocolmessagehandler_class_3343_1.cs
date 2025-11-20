using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Net.Services;

namespace SvgFileHandlerDemo
{
    // 1️⃣ Custom handler – inherits the built‑in file: handler
    public class LoggingFileHandler : FileProtocolMessageHandler
    {
        // 2️⃣ Override Invoke – this is called for each file: request
        public override void Invoke(INetworkOperationContext context)
        {
            // The context object gives you access to the request details.
            // Here we simply write the requested URI to the console.
            Console.WriteLine($"[FileProtocol] Request: {context.RequestUri}");
        }
    }

    class Program
    {
        static void Main()
        {
            // 3️⃣ Obtain the default network service used by Aspose.SVG
            INetworkService networkService = new NetworkService();

            // 4️⃣ Register our custom handler
            networkService.MessageHandlers.Add(new LoggingFileHandler());

            // 5️⃣ Load an SVG that is stored locally (file: URI)
            //    The network service with our handler will be used automatically.
            var svgPath = @"file:///C:/Temp/example.svg";
            var document = new SvgDocument(svgPath, networkService);

            // (Optional) Do something with the document – e.g., render or save.
            Console.WriteLine("SVG loaded successfully.");
        }
    }
}
