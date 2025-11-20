using System;
using Aspose.Svg;                     // core Aspose.SVG namespace
using Aspose.Svg.Net;                 // networking helpers
using Aspose.Svg.Net.Headers;         // header value classes

class Program
{
    static void Main()
    {
        // 1. Create a ContentHeaders instance (default ctor is documented)
        ContentHeaders contentHeaders = new ContentHeaders();

        // 2. Get the built‑in Content‑Type header value
        ContentTypeHeaderValue contentType = contentHeaders.ContentType;
        Console.WriteLine($"Default Content‑Type header: {contentType}");

        // 3. Build a custom generic header (name/value pair)
        NameValueHeaderValue customHeader = new NameValueHeaderValue();
        // The class only guarantees ToString(); we can set the value via its ctor or properties
        // if they exist – here we just demonstrate the ToString output.
        Console.WriteLine($"Custom header representation: {customHeader}");
    }
}
