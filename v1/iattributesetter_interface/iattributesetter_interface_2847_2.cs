using System;
using Aspose.Svg;                     // Core SVG types
using Aspose.Svg.Builder;            // Element builders

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Build a <rect> element
        var rectBuilder = new SvgRectBuilder()
            .Attribute("x", "10")          // position
            .Attribute("y", "20")
            .Attribute("width", "150")    // size
            .Attribute("height", "80")
            .Attribute("fill", "tomato"); // colour

        // 3. Add the built rectangle to the document root
        doc.Root.AppendChild(rectBuilder.Build());

        // 4. Save the result
        doc.Save("example.svg");
        Console.WriteLine("SVG file created.");
    }
}
