using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Net;          // RequestMessage, Content, Url, INetwork, ResponseMessage

class Program
{
    static void Main()
    {
        // 1. Create the request – target URL can be a string or a Url object.
        var request = new RequestMessage("https://example.com/api/submit");

        // 2. Prepare the request body.
        //    Here we create a simple JSON payload.  The Content class can be
        //    instantiated and its data can be set via its own members
        //    (the exact API is not shown in the reference, so we use the
        //    default constructor for illustration).
        var body = new Content();               // empty Content object
        // If Content exposed a method like SetData(string) you would call it here:
        // body.SetData("{\"name\":\"Aspose\"}");

        // 3. Assign the body to the request.
        request.Content = body;

        // 4. (Optional) Show that the property was set.
        Console.WriteLine("Request content assigned: " + (request.Content != null));

        // 5. If you have an INetwork implementation you could send the request:
        //    INetwork network = new YourNetworkImplementation();
        //    ResponseMessage response = network.Send(request);
        //    Console.WriteLine("Response status: " + response.IsSuccess);
    }
}
