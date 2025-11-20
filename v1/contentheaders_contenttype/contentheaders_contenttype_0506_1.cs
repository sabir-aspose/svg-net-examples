using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Net;                // Contains Content and ContentHeaders
using Aspose.Svg.Net.Headers;        // Contains ContentTypeHeaderValue

class Program
{
    static void Main()
    {
        // Create a Content object – this is the object that holds HTTP‑like content.
        // (In a real scenario the Content could be obtained from a request/response.)
        Content content = new Content();

        // Access the headers collection.
        ContentHeaders headers = content.Headers;

        // Read the Content‑Type header (may be null if not set).
        ContentTypeHeaderValue ct = headers.ContentType;

        if (ct != null)
        {
            Console.WriteLine($"Media type : {ct.MediaType}");
            Console.WriteLine($"Charset    : {ct.CharSet}");
        }
        else
        {
            Console.WriteLine("Content-Type header is not set.");
        }
    }
}
