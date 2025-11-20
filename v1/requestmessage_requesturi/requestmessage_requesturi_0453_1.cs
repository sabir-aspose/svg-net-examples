using System;
using Aspose.Svg.Net;          // contains RequestMessage, Url, INetwork, ResponseMessage

class Program
{
    static void Main()
    {
        // 1. Create a request – you can pass a string or a Url to the ctor.
        var request = new RequestMessage("https://example.com/sample.svg");

        // 2. Change / read the request URI via RequestUri property.
        request.RequestUri = new Url("https://example.com/another.svg");
        Console.WriteLine("Request will be sent to: " + request.RequestUri);

        // 3. (Optional) Send the request if you have an INetwork implementation.
        //    INetwork network = new Network();          // concrete class not shown in docs
        //    ResponseMessage response = network.Send(request);
        //    Console.WriteLine("Success: " + response.IsSuccess);
    }
}
