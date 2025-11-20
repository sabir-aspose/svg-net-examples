using System;
using Aspose.Svg;               // core Aspose.SVG namespace
using Aspose.Svg.Net;           // contains Content and ContentHeaders
using Aspose.Svg.Net.Headers;   // header‑related classes

class Program
{
    static void Main()
    {
        // Create a Content object (represents an HTTP content payload)
        Content content = new Content();

        // Obtain the HTTP headers for that content
        ContentHeaders headers = content.Headers;

        // The Content-Type header is exposed through ContentHeaders.ContentType
        var contentType = headers.ContentType;   // type: ContentTypeHeaderValue

        // Example: read the character‑set defined for the content (if any)
        Console.WriteLine("Content‑Type charset: " + contentType.CharSet);
    }
}
