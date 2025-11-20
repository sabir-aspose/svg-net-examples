using System;
using Aspose.Svg.Net;                 // INetworkOperationContext, RequestMessage, ResponseMessage
using Aspose.Svg.Net.MessageHandlers; // MessageHandler

// A very simple handler that logs the request and creates a dummy response.
class LoggingHandler : MessageHandler
{
    public override void Invoke(INetworkOperationContext context)
    {
        // Log the request URL (if any)
        Console.WriteLine("Request URL: " + context.Request?.Url);

        // Create a minimal response – in real code the network layer would fill this.
        var resp = new ResponseMessage
        {
            StatusCode = 200,
            ReasonPhrase = "OK",
            // Body can be set here if needed, e.g. resp.Body = "...";
        };
        context.Response = resp;
    }
}

class Program
{
    static void Main()
    {
        // 1. Build a request message.
        var request = new RequestMessage
        {
            Url = "https://example.com/sample.svg",
            Method = HttpMethod.Get   // HttpMethod exists in the API
        };

        // 2. Create the operation context and attach the request.
        INetworkOperationContext ctx = new NetworkOperationContext
        {
            Request = request
        };

        // 3. Run the custom handler.
        var handler = new LoggingHandler();
        handler.Invoke(ctx);

        // 4. Examine the response produced by the handler.
        Console.WriteLine($"Response: {ctx.Response.StatusCode} {ctx.Response.ReasonPhrase}");
    }
}

// Simple concrete implementation of the interface – only needed for the demo.
class NetworkOperationContext : INetworkOperationContext
{
    public RequestMessage Request { get; set; }
    public ResponseMessage Response { get; set; }
}
