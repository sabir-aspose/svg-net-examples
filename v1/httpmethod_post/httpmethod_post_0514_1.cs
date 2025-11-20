using System;
using Aspose.Svg.Net;          // HttpMethod, RequestMessage

class Program
{
    static void Main()
    {
        // Create a request message (e.g., to a REST endpoint)
        var request = new RequestMessage();

        // Tell the request to use the HTTP POST method
        request.Method = HttpMethod.Post;

        // For demonstration, show which method is set
        Console.WriteLine($"Request method: {request.Method}");
    }
}
