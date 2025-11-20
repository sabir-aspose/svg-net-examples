using System;
using System.Net;                 // HttpStatusCode
using Aspose.Svg;                 // Aspose.SVG namespace
using Aspose.Svg.Net;             // ResponseMessage, INetwork, RequestMessage

class Program
{
    static void Main()
    {
        // Create a simple request (e.g., GET a remote SVG file)
        var request = new RequestMessage(new Url("https://example.com/sample.svg"));

        // Send the request using the default network implementation
        INetwork network = new Network();          // built‑in implementation
        using (ResponseMessage response = network.Send(request))
        {
            // Check whether the request succeeded
            Console.WriteLine($"IsSuccess = {response.IsSuccess}");

            // Optional: show the status code and, if successful, the content length
            Console.WriteLine($"Status: {(int)response.StatusCode} {response.StatusCode}");
            if (response.IsSuccess && response.Content != null)
                Console.WriteLine($"Content size: {response.Content.Length} bytes");
        }
    }
}
