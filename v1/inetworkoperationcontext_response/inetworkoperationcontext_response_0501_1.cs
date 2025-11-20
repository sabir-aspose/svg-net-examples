using System;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;
using Aspose.Svg.Net;          // for RequestMessage / ResponseMessage

// 1. Custom handler that reads the response from the context
class LogResponseHandler : HttpProtocolMessageHandler
{
    public override void Invoke(INetworkOperationContext context)
    {
        // The response is already populated by the network layer
        ResponseMessage resp = context.Response;

        Console.WriteLine($"[LogResponseHandler] Status: {resp.StatusCode}");
        Console.WriteLine($"[LogResponseHandler] Content length: {resp.Content?.Length ?? 0}");
    }
}

class Program
{
    static void Main()
    {
        // 2. Create a network service and attach the custom handler
        var networkService = new Aspose.Svg.Services.NetworkService();
        networkService.MessageHandlers.Add(new LogResponseHandler());

        // 3. Build a request (e.g., load an external SVG file)
        var request = new RequestMessage("https://example.com/sample.svg");

        // 4. Send the request through the network service
        ResponseMessage response = networkService.Send(request);

        // 5. The handler above already printed the response info.
        //    You can also use the response directly here:
        Console.WriteLine($"Main: Received {response.StatusCode}");
    }
}
