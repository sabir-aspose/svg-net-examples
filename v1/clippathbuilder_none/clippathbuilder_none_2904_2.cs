using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Add a simple rectangle (just to have an element)
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "40");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // 3. Build a clip‑path value that disables clipping
        string clipPath = new ClipPathBuilder()
                              .None()   // ← disables clipping
                              .Build(); // returns "none"

        // 4. Apply the value to the rectangle's style (or directly to the attribute)
        rect.SetAttribute("clip-path", clipPath);

        // 5. Save the SVG (optional – just to see the result)
        doc.Save("output.svg");
        Console.WriteLine($"clip-path set to: {clipPath}");
    }
}
