using System;
using Aspose.Svg;               // Aspose.Svg namespace
using Aspose.Svg.Net;           // RequestMessage lives here

class Program
{
    static void Main()
    {
        // The using‑statement guarantees Dispose() is called automatically.
        using (var request = new RequestMessage("https://example.com/api"))
        {
            // Set a few typical properties (all are documented in the API).
            request.Method = HttpMethod.Get;
            request.Timeout = 5000;               // 5 seconds
            request.PreAuthenticate = true;

            // (In a real scenario you would pass the request to a network service
            //  that executes it and returns a ResponseMessage.)
            Console.WriteLine($"Request URI : {request.RequestUri}");
            Console.WriteLine($"Method      : {request.Method}");
        }   // <-- Dispose() is invoked here

        Console.WriteLine("RequestMessage has been disposed.");
    }
}
