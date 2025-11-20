using System;
using Aspose.Svg;               // core Aspose.SVG types
using Aspose.Svg.Net;           // INetwork, RequestMessage, ResponseMessage
using Aspose.Svg.Net.Http;      // HttpMethod (shown in the docs)

class Program
{
    static void Main()
    {
        // 1. Build the request
        var request = new RequestMessage
        {
            Url    = new Uri("https://example.com/sample.svg"),
            Method = HttpMethod.Get   // GET request
        };

        // 2. Obtain a concrete INetwork implementation.
        //    Aspose.SVG supplies one internally (e.g., NetworkService).
        //    Here we just illustrate the call; replace with the real type.
        INetwork network = /* new Network() or service.GetNetwork() */ null;

        // 3. Send the request and get the response
        ResponseMessage response = network.Send(request);

        // 4. Inspect the result
        Console.WriteLine($"Status: {response.StatusCode}");
        Console.WriteLine("Body (first 200 chars):");
        Console.WriteLine(response.Body.Substring(0, Math.Min(200, response.Body.Length)));
    }
}
