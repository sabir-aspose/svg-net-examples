using System;
using System.Net;
using Aspose.Svg;               // core namespace
using Aspose.Svg.Net;           // contains ResponseMessage

class Program
{
    static void Main()
    {
        // 1. Create a response with a status code (e.g. 200 OK)
        var response = new ResponseMessage(HttpStatusCode.OK);

        // 2. Fill some useful fields
        response.StatusCode   = HttpStatusCode.OK;               // same as ctor value
        response.ResponseUri  = new Url("https://example.com/logo.svg");
        response.Content      = "<svg><!-- sample SVG --></svg>";

        // 3. Inspect the result
        Console.WriteLine($"Status : {(int)response.StatusCode} {response.StatusCode}");
        Console.WriteLine($"Success: {response.IsSuccess}");
        Console.WriteLine($"URI    : {response.ResponseUri}");
        Console.WriteLine("Content:");
        Console.WriteLine(response.Content);

        // 4. Release unmanaged resources (optional, using‑statement works as well)
        response.Dispose();
    }
}
