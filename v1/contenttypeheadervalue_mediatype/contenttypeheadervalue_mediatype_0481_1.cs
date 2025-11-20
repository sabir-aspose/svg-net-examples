using System;
using Aspose.Svg;                     // MimeType
using Aspose.Svg.Net.Headers;        // ContentTypeHeaderValue

class Program
{
    static void Main()
    {
        // Create a new Content‑Type header value
        var contentType = new ContentTypeHeaderValue();

        // Set the media type to "image/svg+xml"
        contentType.MediaType = new MimeType
        {
            Type    = "image",       // main type
            SubType = "svg+xml"      // sub‑type
        };

        // (optional) specify character set
        contentType.CharSet = "utf-8";

        // Show the resulting header string
        Console.WriteLine(contentType.ToString());
        // Example output:  Content-Type: image/svg+xml; charset=utf-8
    }
}
