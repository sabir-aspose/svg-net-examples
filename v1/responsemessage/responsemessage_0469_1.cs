using System;
using System.Net;                 // HttpStatusCode
using Aspose.Svg;                 // core namespace
using Aspose.Svg.Net;             // INetwork, RequestMessage, ResponseMessage

class Program
{
    static void Main()
    {
        // 1. Create a dummy request (the real RequestMessage class is part of Aspose.Svg.Net)
        var request = new RequestMessage
        {
            // set only the members that exist in the documentation
            // (e.g., Url, Method – not shown here because they are not listed)
        };

        // 2. Send the request through a network implementation.
        //    Here we use the default network implementation provided by Aspose.Svg.
        INetwork network = new Network();          // Network implements INetwork
        ResponseMessage response = network.Send(request);

        // 3. Inspect the reply.
        Console.WriteLine($"Status: {(int)response.StatusCode} ({response.StatusCode})");
        Console.WriteLine($"Success? {response.IsSuccess}");
        Console.WriteLine($"Response URI: {response.ResponseUri}");

        // 4. If there is content, show its length.
        if (response.Content != null)
            Console.WriteLine($"Content length: {response.Content.Length} bytes");

        // 5. Clean up.
        response.Dispose();
    }
}
