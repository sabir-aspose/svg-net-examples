using System;
using System.Net;                 // for HttpStatusCode
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Net;             // network‑related types

class Program
{
    static void Main()
    {
        // 1️⃣ Create a request that would be sent to a remote SVG resource.
        var request = new RequestMessage
        {
            // The URL is stored in the RequestMessage.RequestUri property
            RequestUri = new Url("https://example.com/sample.svg")
        };

        // 2️⃣ Simulate a response (normally you would get this from INetwork.Send).
        var response = new ResponseMessage(HttpStatusCode.OK)
        {
            // Attach the request that generated this response.
            Request = request,
            // Optional: set some content so the response looks realistic.
            Content = "<svg><!-- dummy SVG --></svg>"
        };

        // 3️⃣ Use the Request property – e.g., print the original request URL.
        Console.WriteLine("Response status : " + response.StatusCode);
        Console.WriteLine("Was success?   : " + response.IsSuccess);
        Console.WriteLine("Original URL   : " + response.Request.RequestUri);
    }
}
