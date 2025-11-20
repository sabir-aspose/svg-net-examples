using System;
using Aspose.Svg;          // Namespace that contains MimeType

class Program
{
    static void Main()
    {
        // Implicit conversion from string to MimeType is supported
        MimeType pngMime   = "image/png";
        MimeType jpegMime  = "image/jpeg";

        // Create another instance from the same string value
        MimeType anotherPng = new MimeType("image/png");

        // Equality comparison – calls MimeType.op_Equality
        bool arePngEqual   = pngMime == anotherPng;   // true
        bool areDifferent  = pngMime == jpegMime;    // false

        Console.WriteLine($"pngMime == anotherPng : {arePngEqual}");
        Console.WriteLine($"pngMime == jpegMime   : {areDifferent}");

        // You can also use the inequality operator (which internally uses op_Inequality)
        Console.WriteLine($"pngMime != jpegMime   : {pngMime != jpegMime}");
    }
}
