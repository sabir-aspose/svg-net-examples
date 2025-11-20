using System;
using System.Net;                     // HttpStatusCode
using Aspose.Svg.Net;                 // ResponseMessage, Url

class Program
{
    static void Main()
    {
        // Create a response with a 200 OK status
        var response = new ResponseMessage(HttpStatusCode.OK);

        // Set the URI that the response represents
        response.ResponseUri = new Url("https://example.com/assets/logo.svg");

        // Retrieve and display the URI
        Console.WriteLine("Response URI: " + response.ResponseUri);
        // Optional: check success flag
        Console.WriteLine("Is success? " + response.IsSuccess);
    }
}
