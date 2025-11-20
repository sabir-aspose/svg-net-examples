using System;
using Aspose.Svg.Net;               // Core Aspose.SVG namespace
using Aspose.Svg.Net.Headers;       // Header classes

class Program
{
    static void Main()
    {
        // 1️⃣ Create a Content‑Type header value
        var contentType = new ContentTypeHeaderValue
        {
            // MIME type for an SVG document
            MediaType = new MimeType("image/svg+xml"),
            // Character set used for the SVG text
            CharSet   = "utf-8"
        };

        // 2️⃣ Show the generated header string
        Console.WriteLine(contentType.ToString());   // Output: Content-Type: image/svg+xml; charset=utf-8

        // 3️⃣ Use it with Aspose.SVG's ContentHeaders (e.g. when sending a response)
        var responseHeaders = new ResponseHeaders();
        // The ContentHeaders.ContentType property is read‑only, but you can replace the whole
        // header collection if needed. Here we just demonstrate accessing it:
        responseHeaders.ContentHeaders.ContentType = contentType;

        // Verify the header stored in the response object
        Console.WriteLine(responseHeaders.ContentHeaders.ContentType);
    }
}
