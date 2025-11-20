using System;
using Aspose.Svg.Net;   // contains HttpMethod and RequestMessage

class Program
{
    static void Main()
    {
        // Create a new request message (e.g., for a REST call)
        var request = new RequestMessage();

        // Tell the request to use the HTTP PUT method
        request.Method = HttpMethod.Put;

        // Show which method is set
        Console.WriteLine($"Request method: {request.Method}");
        // Output: Request method: PUT
    }
}
