using System;
using Aspose.Svg.Net;               // ResponseHeaders, ResponseMessage, Content
using Aspose.Svg.Net.Headers;       // ContentTypeHeaderValue

class Program
{
    static void Main()
    {
        // In a real scenario the ResponseMessage is returned by an Aspose.SVG operation
        // (e.g., a request to a web service). Here we create a stub just to show the API.
        ResponseMessage response = CreateStubResponse();

        // Get the Content‑Type header value
        ContentTypeHeaderValue ct = response.Headers.ContentType;

        if (ct != null)
        {
            Console.WriteLine($"Media type : {ct.MediaType}");
            Console.WriteLine($"Charset    : {ct.CharSet}");
        }
        else
        {
            Console.WriteLine("The response does not contain a Content‑Type header.");
        }
    }

    // Stub method – replace with the actual call that returns a ResponseMessage
    static ResponseMessage CreateStubResponse()
    {
        var headers = new ResponseHeaders();   // Filled by the library in a real call
        var content = new Content();           // Body of the response
        return new ResponseMessage { Headers = headers, Content = content };
    }
}
