using System;
using Aspose.Svg.Net;          // INetworkOperationContext, RequestMessage, ResponseMessage
using Aspose.Svg.Net;          // MessageHandler

// 1. Build the request that we want to send.
var request = new RequestMessage
{
    // The URL of the SVG to load – you can set other members (Method, Headers, etc.) if needed.
    Url = new Uri("https://example.com/sample.svg")
};

// 2. Create a context and assign the request.
INetworkOperationContext context = new NetworkOperationContext(); // concrete class provided by Aspose
context.Request = request;

// 3. Simple handler that logs the request URL.
class LogRequestHandler : MessageHandler
{
    public override void Invoke(INetworkOperationContext ctx)
    {
        Console.WriteLine("Sending request to: " + ctx.Request.Url);
        // Normally you would call the next handler or the network here.
    }
}

// 4. Run the handler.
var handler = new LogRequestHandler();
handler.Invoke(context);
