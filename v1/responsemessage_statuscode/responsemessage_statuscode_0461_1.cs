using System;
using System.Net;                 // HttpStatusCode
using Aspose.Svg.Net;            // ResponseMessage

class Program
{
    static void Main()
    {
        // 1. Create a response with an initial status code (200 OK)
        var response = new ResponseMessage(HttpStatusCode.OK);

        // 2. Read the current status code
        Console.WriteLine($"Initial status: {(int)response.StatusCode} {response.StatusCode}");

        // 3. Change the status code to simulate an error (404 NotFound)
        response.StatusCode = HttpStatusCode.NotFound;

        // 4. Check the new status and the IsSuccess flag
        Console.WriteLine($"Updated status: {(int)response.StatusCode} {response.StatusCode}");
        Console.WriteLine($"IsSuccess? {response.IsSuccess}");

        // 5. Clean up
        response.Dispose();
    }
}
