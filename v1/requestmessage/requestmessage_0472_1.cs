using System;
using System.Net;
using Aspose.Svg.Net;          // RequestMessage, ResponseMessage, INetwork
using Aspose.Svg;               // (optional, for other SVG operations)

class Program
{
    static void Main()
    {
        // 1. Build the request – the URL points to a remote SVG resource.
        var request = new RequestMessage("https://example.com/assets/logo.svg");

        // 2. Choose the HTTP verb.
        request.Method = HttpMethod.Get;

        // 3. Enable pre‑authentication and supply credentials (basic auth example).
        request.PreAuthenticate = true;
        request.Credentials = new NetworkCredential("user", "password");

        // 4. Send the request using the Aspose.SVG network implementation.
        //    INetwork is the low‑level interface; the default implementation is obtained
        //    via the static Network class (provided by the library).
        INetwork network = Network.Default;          // <-- uses the built‑in handler
        ResponseMessage response = network.Send(request);

        // 5. Check the result.
        Console.WriteLine($"Success : {response.IsSuccess}");
        Console.WriteLine($"Status  : {response.StatusCode}");
        // (response.Content contains the SVG data if IsSuccess == true)
    }
}
