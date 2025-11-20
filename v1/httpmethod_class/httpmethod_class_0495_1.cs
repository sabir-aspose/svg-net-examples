using System;
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Net;            // contains HttpMethod and RequestMessage

class Program
{
    static void Main()
    {
        // Create a request message and set its HTTP method to GET
        var request = new RequestMessage();
        request.Method = HttpMethod.Get;          // use the built‑in GET verb

        // Compare the method with another verb
        if (request.Method == HttpMethod.Get)
        {
            Console.WriteLine("The request uses HTTP GET.");
        }

        // Use a custom verb created via the constructor
        request.Method = new HttpMethod("PATCH");
        Console.WriteLine($"Custom method set to: {request.Method}");
    }
}
