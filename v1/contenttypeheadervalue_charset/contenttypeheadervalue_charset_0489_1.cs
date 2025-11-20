using System;
using Aspose.Svg.Net.Headers;   // ContentTypeHeaderValue lives here

class Program
{
    static void Main()
    {
        // Create a Content‑Type header value
        var header = new ContentTypeHeaderValue
        {
            // Set the MIME type (optional – you can leave it null if you only need the charset)
            // MediaType = new MimeType("image/svg+xml"),

            // Specify the character set for the content
            CharSet = "utf-8"
        };

        // The header can now be attached to a response, request, etc.
        // For demonstration, just print its string representation.
        Console.WriteLine("Content‑Type header: " + header.ToString());
    }
}
