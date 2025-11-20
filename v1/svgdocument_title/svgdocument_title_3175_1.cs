using System;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document from disk
        var doc = new SVGDocument("sample.svg");

        // 2. Retrieve the title that is defined inside the <title> element
        string title = doc.Title;

        // 3. Show the result
        Console.WriteLine($"SVG title: {title}");
    }
}
