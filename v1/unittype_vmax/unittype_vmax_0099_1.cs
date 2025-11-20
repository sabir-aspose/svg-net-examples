using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;          // UnitType lives here
using Aspose.Svg.Dom;              // basic SVG DOM classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (default viewport 200 × 200)
        var doc = new SVGDocument();

        // 2. Create a <rect> element
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");

        // 3. Use UnitType.Vmax for width/height (50 vmax = 50 % of larger side)
        //    The Length constructor takes a numeric value and a UnitType.
        rect.Width = new Length(50, UnitType.Vmax);
        rect.Height = new Length(50, UnitType.Vmax);
        rect.SetAttribute("fill", "steelblue");

        // 4. Append the rectangle to the SVG root
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG to a file
        const string outPath = "vmax_example.svg";
        doc.Save(outPath);
        Console.WriteLine($"SVG saved to {outPath}");
    }
}
