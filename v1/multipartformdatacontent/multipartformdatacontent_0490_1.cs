using System;
using Aspose.Svg.Net;          // API namespace
using Aspose.Svg.Net;          // for Content‑derived classes

class Program
{
    static void Main()
    {
        // 1. Create the multipart/form‑data container
        var multipart = new MultipartFormDataContent();

        // 2. Prepare some data – here a simple SVG file as a byte array
        byte[] svgBytes = System.Text.Encoding.UTF8.GetBytes(
            "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>" +
            "<circle cx='50' cy='50' r='40' fill='green' /></svg>");

        // 3. Wrap the bytes in a Content object
        var svgContent = new ByteArrayContent(svgBytes);

        // 4. Add the content to the multipart body
        //    – field name = "file"
        //    – file name  = "sample.svg"
        multipart.Add(svgContent, "file", "sample.svg");

        // 5. Inspect the generated headers (for demonstration)
        Console.WriteLine("Content-Type: " + multipart.Headers.ContentType);
        foreach (var header in multipart.Headers)
        {
            Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
        }
    }
}
