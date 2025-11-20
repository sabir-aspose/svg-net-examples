using System;
using System.Net;
using Aspose.Svg.Net;          // namespace that contains ResponseMessage

class Program
{
    static void Main()
    {
        // Create a simple response with a status code.
        var response = new ResponseMessage(HttpStatusCode.OK);

        // (optional) set some properties to illustrate the object is usable.
        response.Content = new Content();               // empty content
        response.IsSuccess;                             // true for 200‑OK

        Console.WriteLine($"Status: {(int)response.StatusCode}  Success: {response.IsSuccess}");

        // When the response is no longer needed, release its resources.
        response.Dispose();

        // After Dispose you should not access the object any more.
    }
}
