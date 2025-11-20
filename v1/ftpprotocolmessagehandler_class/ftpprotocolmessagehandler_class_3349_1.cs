using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;

namespace SvgFtpDemo
{
    // 1️⃣ Custom FTP handler – we only need the constructor and the Invoke method.
    public class MyFtpHandler : FtpProtocolMessageHandler
    {
        // The base class already provides a parameter‑less ctor, but we expose it explicitly.
        public MyFtpHandler() : base() { }

        // 2️⃣ Override Invoke – the SVG engine passes an INetworkOperationContext.
        public override void Invoke(INetworkOperationContext context)
        {
            // The context gives us access to the requested URI.
            // (Only the existence of the parameter is guaranteed by the docs.)
            Console.WriteLine($"[MyFtpHandler] FTP request for: {context.RequestUri}");

            // You could add custom authentication, download the data yourself,
            // write it into context.ResponseStream, etc.
            // For this minimal demo we just let the default processing continue.
        }
    }

    class Program
    {
        static void Main()
        {
            // 3️⃣ Register the custom handler so the SVG engine will call it.
            // MessageHandlerRegistry is the central place where Aspose.SVG keeps handlers.
            MessageHandlerRegistry.Register(new MyFtpHandler());

            // Load an SVG that contains an ftp: image reference.
            // The engine will invoke MyFtpHandler.Invoke for that resource.
            var svgDoc = new SVGDocument("sample-with-ftp-image.svg");

            // Render or manipulate the document as usual.
            var renderer = new SVGRenderer();
            renderer.Render(svgDoc, "output.png");

            Console.WriteLine("Rendering completed.");
        }
    }
}
