using System;
using Aspose.Svg.Net;          // contains RequestMessage and RequestHeaders

class Program
{
    static void Main()
    {
        // Create a request message (e.g., for a remote SVG resource)
        var request = new RequestMessage();

        // Access the RequestHeaders collection
        RequestHeaders headers = request.Headers;

        // Set a few common headers
        headers["User-Agent"] = "Aspose.SVG Demo";
        headers["Accept"]     = "image/svg+xml";

        // Read back a header value
        Console.WriteLine("User‑Agent header: " + headers["User-Agent"]);

        // List all header names that are present
        Console.WriteLine("All header keys:");
        foreach (string key in headers.AllKeys)
            Console.WriteLine($"  {key}");
    }
}
