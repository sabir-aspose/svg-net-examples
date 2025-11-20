using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Services;

namespace SvgNetworkDemo
{
    // 1️⃣ A simple handler that writes the request URL to the console
    public class LoggingHandler : MessageHandler
    {
        public override void Invoke(INetworkOperationContext context)
        {
            // The request that is about to be sent
            var request = context.Request;
            Console.WriteLine($"[LoggingHandler] Sending request to: {request.Uri}");
            
            // You can also modify the request here, e.g. add a header:
            // request.Headers["X-My-Header"] = "value";
        }
    }

    class Program
    {
        static void Main()
        {
            // 2️⃣ Obtain the default network service (implementation supplied by Aspose.SVG)
            INetworkService networkService = new NetworkService();   // concrete class provided by the library

            // 3️⃣ Add our custom handler to the collection
            networkService.MessageHandlers.Add(new LoggingHandler());

            // 4️⃣ Build a request (the URI can be any SVG resource)
            var request = new RequestMessage(new Uri("https://example.com/sample.svg"));

            // 5️⃣ Send the request – the LoggingHandler will be invoked automatically
            //    INetworkService also implements INetwork, so we can call Send directly.
            ResponseMessage response = ((INetwork)networkService).Send(request);

            // 6️⃣ Use the response (for demo we just print the status)
            Console.WriteLine($"Response status: {response.StatusCode}");
        }
    }
}
