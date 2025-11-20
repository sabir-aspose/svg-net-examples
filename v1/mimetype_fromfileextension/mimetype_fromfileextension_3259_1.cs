using System;
using Aspose.Svg;          // Namespace that contains MimeType

class Program
{
    static void Main()
    {
        // 1. Provide a file name (extension is what matters)
        string fileName = "example.svg";

        // 2. Create a MimeType from the extension
        MimeType mime = MimeType.FromFileExtension(fileName);

        // 3. Inspect the resulting MIME type
        Console.WriteLine($"Full MIME: {mime}");          // implicit ToString()
        Console.WriteLine($"Type    : {mime.Type}");      // e.g. "image"
        Console.WriteLine($"SubType : {mime.SubType}");   // e.g. "svg+xml"
    }
}
