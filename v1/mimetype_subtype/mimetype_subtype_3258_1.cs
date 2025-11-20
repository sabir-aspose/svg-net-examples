using System;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // 1. Create a MimeType from a literal string
        MimeType mimeFromString = new MimeType("image/svg+xml");

        // 2. Or create a MimeType from a file extension
        MimeType mimeFromExt = MimeType.FromFileExtension("picture.svg");

        // 3. Display the full MIME string, the Type and the SubType
        PrintMimeInfo("From string", mimeFromString);
        PrintMimeInfo("From extension", mimeFromExt);
    }

    static void PrintMimeInfo(string label, MimeType mime)
    {
        Console.WriteLine($"{label}:");
        Console.WriteLine($"  Full   : {mime}");          // implicit ToString()
        Console.WriteLine($"  Type   : {mime.Type}");    // primary type
        Console.WriteLine($"  SubType: {mime.SubType}"); // sub‑media type
        Console.WriteLine();
    }
}
