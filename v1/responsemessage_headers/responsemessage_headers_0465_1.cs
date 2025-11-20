using System;
using System.Net;                 // HttpStatusCode
using Aspose.Svg.Net;            // ResponseMessage, ResponseHeaders

class Program
{
    static void Main()
    {
        // Create a response with a status code (e.g. 200 OK)
        var response = new ResponseMessage(HttpStatusCode.OK);

        // Optionally set a header – the collection behaves like WebHeaderCollection
        response.Headers.Add("X-My-Header", "DemoValue");
        response.Headers.Add("Content-Type", "image/svg+xml");

        // Read some header values
        string contentType = response.Headers.ContentType;          // shortcut property
        string customHeader = response.Headers["X-My-Header"];      // indexer

        Console.WriteLine($"Status : {response.StatusCode}");
        Console.WriteLine($"Content-Type : {contentType}");
        Console.WriteLine($"X-My-Header  : {customHeader}");
    }
}
