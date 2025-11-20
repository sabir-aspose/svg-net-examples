using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDocument = new SVGDocument();

        // 2. Add a rectangle element.
        var rect = svgDocument.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "steelblue");

        // 3. Demonstrate using UnitType – here we set the stroke‑width
        //    using a Dimension with UnitType.Real (a real‑number unit).
        var strokeWidth = new Unit(2, UnitType.Real);   // 2 px (real number)
        rect.SetAttribute("stroke-width", strokeWidth.ToString());

        // 4. Append the rectangle to the SVG root.
        svgDocument.RootElement.AppendChild(rect);

        // 5. Render the SVG to a file (or just save the XML).
        svgDocument.Save("output.svg");

        Console.WriteLine("SVG file created: output.svg");
    }
}
