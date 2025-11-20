using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Build a <rect> element and attach a JavaScript handler to its onload event
        var rectBuilder = doc.RootElement
            .AddChild<SvgRect>()
            .SetAttribute("x", "10")
            .SetAttribute("y", "10")
            .SetAttribute("width", "100")
            .SetAttribute("height", "50")
            .SetAttribute("fill", "steelblue")
            // The OnLoad extension adds the onload attribute
            .OnLoad("console.log('Rectangle loaded');");

        // Save the SVG to a file
        doc.Save("example.svg");
        Console.WriteLine("SVG file created.");
    }
}
