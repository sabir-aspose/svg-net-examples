using System;
using Aspose.Svg;          // <-- required namespace

class Program
{
    static void Main()
    {
        // 1. Build a MimeType from a literal string (implicit conversion works too)
        MimeType svgMime = new MimeType("image/svg+xml");
        // MimeType svgMime = "image/svg+xml";   // also valid

        // 2. Build a MimeType from a file extension
        MimeType pngMime = MimeType.FromFileExtension("picture.png");

        // 3. Show the parts of each MIME type
        Console.WriteLine($"SVG  -> Type: {svgMime.Type}, SubType: {svgMime.SubType}");
        Console.WriteLine($"PNG  -> Type: {pngMime.Type}, SubType: {pngMime.SubType}");

        // 4. Equality check
        bool same = svgMime == "image/svg+xml";   // true because of implicit conversion
        Console.WriteLine($"svgMime == \"image/svg+xml\" ? {same}");

        // 5. Convert back to string (implicit)
        string svgString = svgMime;               // same as svgMime.ToString()
        Console.WriteLine($"String form: {svgString}");
    }
}
