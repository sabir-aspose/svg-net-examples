using System;
using System.Net;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Net;           // Network‑related classes

class Program
{
    static void Main()
    {
        // 1. Initialise a response with HTTP 200 OK
        var response = new ResponseMessage(HttpStatusCode.OK);

        // 2. Prepare some SVG data (the body of the response)
        string svgXml = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                              <circle cx='50' cy='50' r='40' fill='orange' />
                          </svg>";

        // 3. Create a Content object that wraps the SVG string
        var content = new Content
        {
            // The Content class stores the raw body; here we use a string.
            // (The exact constructor overloads are not documented, so we set the body directly.)
            Body = svgXml
        };

        // 4. Attach the content to the response
        response.Content = content;

        // 5. Retrieve and display the body
        Console.WriteLine("Response status: " + response.StatusCode);
        Console.WriteLine("Response body:");
        Console.WriteLine(response.Content.Body);
    }
}
