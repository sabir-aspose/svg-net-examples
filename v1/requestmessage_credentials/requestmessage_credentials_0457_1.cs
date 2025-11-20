using System;
using System.Net;
using Aspose.Svg;
using Aspose.Svg.Net;
using Aspose.Svg.Net.MessageHandlers;

class Program
{
    static void Main()
    {
        // 1. Create a request that points to a protected resource
        var request = new RequestMessage("https://example.com/secure/image.svg")
        {
            Method = HttpMethod.Get,
            // 2. Supply the credentials (user/password)
            Credentials = new NetworkCredential("myUser", "myPassword"),
            // 3. Optional – send the Authorization header on the first call
            PreAuthenticate = true
        };

        // 4. Use the built‑in HTTP handler to execute the request
        var httpHandler = new HttpProtocolMessageHandler();
        var context = httpHandler.Invoke(new NetworkOperationContext { Request = request });

        // 5. The response content (SVG) can be saved or inspected
        var response = context.Response;
        Console.WriteLine($"Status: {response.StatusCode}");
        System.IO.File.WriteAllBytes("downloaded.svg", response.Content);
    }
}
