using System;
using System.Net;
using Aspose.Svg;                 // core Aspose.SVG namespace
using Aspose.Svg.Net;            // RequestMessage, Url, etc.

class Program
{
    static void Main()
    {
        // 1. Create the request message for a protected SVG resource
        var request = new RequestMessage(new Url("https://example.com/protected/image.svg"));

        // 2. Provide the credentials (user/password, domain optional)
        request.Credentials = new NetworkCredential("user", "password");

        // 3. Tell the handler to send the Authorization header immediately
        request.PreAuthenticate = true;

        // (Optional) Show the configured values
        Console.WriteLine($"URI: {request.RequestUri}");
        Console.WriteLine($"Pre‑authenticate: {request.PreAuthenticate}");
        Console.WriteLine($"Credentials set: {request.Credentials != null}");

        // The request can now be passed to a message handler (e.g., HttpProtocolMessageHandler)
        // to fetch the SVG, but the demonstration of the handler is outside the scope of
        // this minimal example.
    }
}
