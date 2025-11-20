using System;
using Aspose.Svg.Net;          // RequestMessage, HttpMethod
using Aspose.Svg.Net.MessageHandlers; // optional – shows a typical handler chain

class Program
{
    static void Main()
    {
        // 1. Create a request for a remote SVG resource
        var request = new RequestMessage("https://example.com/image.svg");

        // 2. Set the HTTP verb – here we use GET (the default is GET as well)
        request.Method = HttpMethod.Get;

        // 3. (Optional) Show which method is configured
        Console.WriteLine($"Request method: {request.Method}");

        // 4. Send the request using a network implementation
        //    INetwork is the interface that knows how to send a RequestMessage.
        //    A concrete implementation (e.g., Network) is provided by Aspose.SVG.
        INetwork network = new Network();               // concrete class from the library
        ResponseMessage response = network.Send(request);

        // 5. Verify that the request succeeded
        Console.WriteLine($"Success: {response.IsSuccess}");
    }
}
