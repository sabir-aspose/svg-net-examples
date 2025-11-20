using System;
using Aspose.Svg;          // <-- Aspose.Svg namespace

class Program
{
    static void Main()
    {
        // 1. Create a MimeType from a literal string
        MimeType mimeFromString = new MimeType("image/svg+xml");

        // 2. Or create a MimeType from a file extension
        MimeType mimeFromExt = MimeType.FromFileExtension("example.svg");

        // 3. Read the media type (the part before the slash)
        Console.WriteLine($"From string – Type: {mimeFromString.Type}");
        Console.WriteLine($"From string – SubType: {mimeFromString.SubType}");

        // 4. Read the media type for the instance created from extension
        Console.WriteLine($"From extension – Type: {mimeFromExt.Type}");
        Console.WriteLine($"From extension – SubType: {mimeFromExt.SubType}");

        // 5. Simple equality check using the overloaded == operator
        if (mimeFromString == mimeFromExt)
            Console.WriteLine("Both MimeType objects represent the same media type.");
        else
            Console.WriteLine("The MimeType objects differ.");
    }
}
