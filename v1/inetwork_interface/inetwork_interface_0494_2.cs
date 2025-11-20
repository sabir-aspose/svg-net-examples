using System;
using Aspose.Svg.Net;          // INetwork, RequestMessage, ResponseMessage

// ------------------------------------------------------------
// A tiny custom network that just writes the request URL
// and returns a dummy 200‑OK response.
// ------------------------------------------------------------
class SimpleNetwork : INetwork
{
    public ResponseMessage Send(RequestMessage message)
    {
        // In a real scenario you would perform the HTTP call here.
        Console.WriteLine($"[SimpleNetwork] Sending request to: {message.Uri}");

        // Build a minimal response object.
        var response = new ResponseMessage();
        response.StatusCode = 200;                     // OK
        response.Content = $"Dummy response for {message.Uri}";
        return response;
    }

    public void Dispose() { /* nothing to clean up */ }
}

// ------------------------------------------------------------
// Using the INetwork interface
// ------------------------------------------------------------
class Program
{
    static void Main()
    {
        // Create a request – set the target URI (other fields can be set as needed).
        var request = new RequestMessage
        {
            Uri = new Uri("https://example.com/sample.svg")
        };

        // Use the network via the INetwork abstraction.
        using (INetwork network = new SimpleNetwork())
        {
            ResponseMessage response = network.Send(request);

            Console.WriteLine($"Status : {response.StatusCode}");
            Console.WriteLine($"Body   : {response.Content}");
        }
    }
}
