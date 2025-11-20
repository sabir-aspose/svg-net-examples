using System;
using Aspose.Svg.Net;               // Content, ContentHeaders
using Aspose.Svg.Net.Headers;       // ContentTypeHeaderValue, MimeType

class Program
{
    static void Main()
    {
        // 1. Create a ContentHeaders collection.
        ContentHeaders headers = new ContentHeaders();

        // 2. Add a Content‑Type header (the indexer works because it inherits WebHeaderCollection).
        headers["Content-Type"] = "image/svg+xml; charset=utf-8";

        // 3. Read the parsed Content‑Type value.
        ContentTypeHeaderValue ct = headers.ContentType;   // returns a ContentTypeHeaderValue
        MimeType media = ct.MediaType;                     // the media‑type part
        string charset = ct.CharSet;                       // the charset part (if any)

        // 4. Show the results.
        Console.WriteLine($"Media type : {media}");
        Console.WriteLine($"Charset    : {charset}");
    }
}
