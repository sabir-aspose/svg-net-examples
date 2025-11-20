using System;
using Aspose.Svg.Net;          // RequestMessage, RequestHeaders
using Aspose.Svg;               // SvgDocument (if you later load an SVG)

class Program
{
    static void Main()
    {
        // Create a request message – this is the object that carries the request.
        var request = new RequestMessage();

        // Access the RequestHeaders collection.
        RequestHeaders headers = request.Headers;

        // Add a couple of custom headers.
        headers["User-Agent"] = "MyAsposeApp/1.0";
        headers["Accept"]     = "image/svg+xml";

        // Show what we have added.
        Console.WriteLine("Request headers:");
        foreach (string key in headers.AllKeys)
            Console.WriteLine($"{key}: {headers[key]}");

        // (Optional) Use the request to load an SVG from a URL.
        // var svg = new SvgDocument();
        // svg.Load(request);   // not shown in the docs, but illustrates the flow
    }
}
