using System;
using System.Collections.Generic;
using Aspose.Svg;          // Namespace that contains MimeType

class Program
{
    static void Main()
    {
        // Create a few MimeType objects from their string values
        MimeType png  = new MimeType("image/png");
        MimeType jpg  = new MimeType("image/jpeg");
        MimeType svg  = new MimeType("image/svg+xml");

        // Show the hash codes
        Console.WriteLine($"PNG  hash: {png.GetHashCode()}");
        Console.WriteLine($"JPG  hash: {jpg.GetHashCode()}");
        Console.WriteLine($"SVG  hash: {svg.GetHashCode()}");

        // Use the hash codes as keys in a Dictionary
        var mimeDictionary = new Dictionary<MimeType, string>
        {
            { png, "Portable Network Graphics" },
            { jpg, "JPEG image" },
            { svg, "Scalable Vector Graphics" }
        };

        // Retrieve a description by MimeType
        MimeType query = new MimeType("image/svg+xml");
        if (mimeDictionary.TryGetValue(query, out string description))
        {
            Console.WriteLine($"Description for {query}: {description}");
        }
    }
}
