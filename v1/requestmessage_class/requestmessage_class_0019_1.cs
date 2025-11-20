using System;
using Aspose.Svg.Net;          // RequestMessage, HttpMethod, INetwork, ResponseMessage

class Program
{
    static void Main()
    {
        // 1️⃣ Create the request – point to an SVG file on the web
        var request = new RequestMessage("https://example.com/sample.svg");

        // 2️⃣ Configure the request (optional but typical)
        request.Method = HttpMethod.Get;      // GET the resource
        request.PreAuthenticate = true;      // send Authorization header if credentials are set
        // request.Headers.Add("Accept", "image/svg+xml");   // you could add custom headers here

        // 3️⃣ Send the request – you need an INetwork implementation (provided by Aspose.SVG)
        INetwork network = /* obtain an INetwork instance, e.g. new Network() */;
        ResponseMessage response = network.Send(request);

        // 4️⃣ Use the response – here we just print the HTTP status code
        Console.WriteLine($"Status: {response.StatusCode}");
    }
}
