using System;
using Aspose.Svg;          // Namespace that contains MimeType

class Program
{
    static void Main()
    {
        // Create a MimeType from a string (explicit constructor or implicit conversion)
        MimeType svgMime = new MimeType("image/svg+xml");
        // Implicit conversion lets us write the same as:
        // MimeType svgMime = "image/svg+xml";

        // Another MimeType to compare with
        MimeType pngMime = new MimeType("image/png");

        // Use the != operator (MimeType.op_Inequality)
        bool areDifferent = svgMime != pngMime;   // true – the types differ
        Console.WriteLine($"svgMime != pngMime ? {areDifferent}");

        // You can also compare a MimeType with a plain string thanks to the implicit conversion
        bool sameAsString = svgMime != "image/svg+xml"; // false – they match
        Console.WriteLine($"svgMime != \"image/svg+xml\" ? {sameAsString}");
    }
}
