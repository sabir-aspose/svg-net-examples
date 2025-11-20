using System;
using Aspose.Svg.Net;          // namespace that contains RequestMessage

class Program
{
    static void Main()
    {
        // Create a request that points to an external SVG resource.
        var request = new RequestMessage("https://example.com/remote.svg");

        // Reduce the waiting time to 5 seconds (5 000 ms).
        request.Timeout = TimeSpan.FromSeconds(5);

        // Show the configured timeout.
        Console.WriteLine($"Request timeout = {request.Timeout.TotalMilliseconds} ms");

        // The request can now be passed to Aspose.SVG services that accept
        // an INetworkOperationContext (not shown here). When the request is
        // executed, it will be cancelled if the server does not answer within
        // the 5‑second window.
    }
}
