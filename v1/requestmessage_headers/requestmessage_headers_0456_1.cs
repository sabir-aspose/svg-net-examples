using System;
using Aspose.Svg;                 // Aspose.SVG namespace
using Aspose.Svg.Net;            // contains RequestMessage, RequestHeaders, etc.

class Program
{
    static void Main()
    {
        // 1. Create a request that points to an SVG resource.
        var request = new RequestMessage("https://example.com/sample.svg");

        // 2. Access the headers collection.
        RequestHeaders headers = request.Headers;

        // 3. (Optional) Inspect a known header – here we just print the type.
        Console.WriteLine($"Headers object type: {headers.GetType().FullName}");

        // 4. The request can now be used with Aspose.SVG networking operations,
        //    e.g., passing it to a loader that respects the headers.
        //    (Actual sending is performed by Aspose.SVG internals, not shown here.)

        // Keep the console window open.
        Console.ReadKey();
    }
}
