using System;
using Aspose.Svg.Net;          // Namespace that contains MultipartFormDataContent
using Aspose.Svg.Net;          // For Content and ByteArrayContent

class Program
{
    static void Main()
    {
        // 1. Create the multipart/form-data container
        var multipart = new MultipartFormDataContent();

        // 2. Prepare some binary data (e.g. an SVG file as bytes)
        byte[] svgBytes = System.Text.Encoding.UTF8.GetBytes("<svg></svg>");

        // 3. Wrap the bytes in a Content object
        var svgContent = new ByteArrayContent(svgBytes);

        // 4. Add the content to the multipart body
        //    - field name: "file"
        //    - file name: "sample.svg"
        multipart.Add(svgContent, "file", "sample.svg");

        // 5. (Optional) Show how many parts were added
        Console.WriteLine($"Multipart contains {multipart.Count} part(s).");
    }
}
