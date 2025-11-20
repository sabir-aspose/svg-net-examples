using System;
using Aspose.Svg;          // <-- required namespace

class Program
{
    static void Main()
    {
        // 1. Build a MimeType from a literal string
        MimeType mimeFromString = new MimeType("image/svg+xml");

        // 2. Build a MimeType from a file extension
        MimeType mimeFromExtension = MimeType.FromFileExtension("logo.svg");

        // 3. Show the parts of the MIME type
        Console.WriteLine($"From string – Type: {mimeFromString.Type}, SubType: {mimeFromString.SubType}");
        Console.WriteLine($"From extension – Type: {mimeFromExtension.Type}, SubType: {mimeFromExtension.SubType}");

        // 4. Implicit conversion to string
        string mimeText = mimeFromString;               // uses implicit operator
        Console.WriteLine($"Implicit string: {mimeText}");

        // 5. Equality check
        bool same = mimeFromString == mimeFromExtension; // uses operator ==
        Console.WriteLine($"Both MIME objects equal? {same}");
    }
}
