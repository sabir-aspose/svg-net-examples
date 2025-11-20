using System;
using System.Net;
using Aspose.Svg;               // core SVG types
using Aspose.Svg.Net;           // RequestMessage, INetwork, etc.

class Program
{
    static void Main()
    {
        // 1. Create a browsing context (the concrete class is provided by Aspose.Svg)
        using (IBrowsingContext ctx = new BrowsingContext())
        {
            // 2. Get the network service from the context
            INetwork network = ctx.Network;

            // 3. Build a simple GET request for an external SVG resource
            var request = new RequestMessage(
                HttpMethod.Get,                     // HTTP verb
                new Uri("https://example.com/logo.svg") // target URL
            );

            // 4. Send the request – the method returns a ResponseMessage
            var response = network.Send(request);

            // 5. Check the result (status code, content length, etc.)
            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Content length: {response.Body?.Length ?? 0} bytes");
        }   // both the browsing context and the network are disposed here
    }
}
