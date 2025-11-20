using System;
using System.Net;
using Aspose.Svg.Net;          // contains ResponseMessage, ResponseHeaders
using Aspose.Svg;               // general Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Create a response message (normally you would get this from a network call)
        var response = new ResponseMessage(HttpStatusCode.OK);

        // Access the headers collection
        ResponseHeaders headers = response.Headers;

        // Example: read the Content‑Type header (may be null if not set)
        var contentType = headers.ContentType;

        Console.WriteLine($"Status code : {(int)response.StatusCode} {response.StatusCode}");
        Console.WriteLine($"Is success  : {response.IsSuccess}");
        Console.WriteLine($"Content‑Type: {(contentType != null ? contentType.ToString() : "not set")}");
    }
}
