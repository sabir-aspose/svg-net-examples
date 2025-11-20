using System;
using Aspose.Svg;          // Namespace that contains MimeType

class Program
{
    static void Main()
    {
        // 1. Create a MimeType from a literal string (implicit conversion works too)
        MimeType mimeFromString = new MimeType("image/svg+xml");

        // 2. Or create a MimeType from a file extension
        MimeType mimeFromExt = MimeType.FromFileExtension("example.svg");

        // 3. Get the textual representation
        string text1 = mimeFromString.ToString();   // "image/svg+xml"
        string text2 = mimeFromExt.ToString();      // "image/svg+xml"

        // 4. Show the values
        Console.WriteLine($"Mime from string : {text1}");
        Console.WriteLine($"Mime from extension : {text2}");

        // 5. You can also use the implicit conversion back to string
        string implicitText = mimeFromString;       // same as ToString()
        Console.WriteLine($"Implicit conversion : {implicitText}");
    }
}
