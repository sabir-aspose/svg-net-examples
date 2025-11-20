using System;
using System.Net;
using Aspose.Svg.Net;          // namespace that contains ResponseMessage, ResponseHeaders

class Program
{
    static void Main()
    {
        // Create a response message (normally you get this from a network call)
        var response = new ResponseMessage(HttpStatusCode.OK);

        // ---- Write a header -------------------------------------------------
        // The indexer is inherited from WebHeaderCollection
        response.Headers["Content-Type"] = "image/svg+xml";

        // ---- Read a header --------------------------------------------------
        // Strongly‑typed access
        ContentTypeHeaderValue ct = response.Headers.ContentType;

        // The ContentTypeHeaderValue can be printed directly or its MediaType used
        Console.WriteLine($"Content‑Type header = {ct}");

        // You can also enumerate all header names
        foreach (string key in response.Headers.AllKeys)
        {
            Console.WriteLine($"{key}: {response.Headers[key]}");
        }
    }
}
