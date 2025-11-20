using System;
using Aspose.Svg;                     // core Aspose.SVG namespace
using Aspose.Svg.Net.Headers;        // contains NameValueHeaderValue and derived classes

class Program
{
    static void Main()
    {
        // Create a concrete header that derives from NameValueHeaderValue.
        // ContentTypeHeaderValue represents the "Content-Type" header.
        var contentType = new ContentTypeHeaderValue();

        // Set the actual value of the header (media type and optional charset).
        contentType.MediaType = "image/svg+xml";
        contentType.CharSet   = "utf-8";

        // The Name property (inherited from NameValueHeaderValue) gives the header name.
        Console.WriteLine($"Header name : {contentType.Name}");
        Console.WriteLine($"Header value: {contentType.Value}");
    }
}
