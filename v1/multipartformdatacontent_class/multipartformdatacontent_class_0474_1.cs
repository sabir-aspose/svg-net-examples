using System;
using System.IO;
using Aspose.Svg.Net;          // namespace that contains the classes
using Aspose.Svg;               // (optional – for other Aspose.Svg types)

class Program
{
    static void Main()
    {
        // 1. Load a file that we want to send (any binary data works)
        byte[] fileBytes = File.ReadAllBytes("sample.png");

        // 2. Wrap the bytes in a ByteArrayContent object
        var fileContent = new ByteArrayContent(fileBytes);

        // 3. Create the multipart/form‑data container
        var multipart = new MultipartFormDataContent();

        // 4. Add the content – give it a field name and the original file name
        multipart.Add(fileContent, "image", "sample.png");

        // 5. Inspect the generated headers (for demonstration)
        Console.WriteLine("Content-Type header:");
        Console.WriteLine(multipart.Headers.ContentType);
    }
}
