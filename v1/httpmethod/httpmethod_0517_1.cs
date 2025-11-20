using System;
using Aspose.Svg;                 // Aspose.SVG assembly
using Aspose.Svg.Net;            // contains HttpMethod and RequestMessage

class Program
{
    static void Main()
    {
        // 1. Use a predefined HTTP verb
        HttpMethod getMethod = HttpMethod.Get;

        // 2. Create a custom verb (e.g., "PATCH")
        HttpMethod patchMethod = (HttpMethod)"PATCH";

        // 3. Build a request message and assign the method
        RequestMessage request = new RequestMessage();
        request.Method = getMethod;          // GET request

        // 4. Show the selected verb
        Console.WriteLine($"Request uses HTTP method: {request.Method.Name}");

        // 5. Change to the custom verb
        request.Method = patchMethod;
        Console.WriteLine($"Request now uses HTTP method: {request.Method.Name}");
    }
}
