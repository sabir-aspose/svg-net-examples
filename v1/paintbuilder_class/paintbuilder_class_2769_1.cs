using System;
using System.Drawing;                 // for System.Drawing.Color
using Aspose.Svg;
using Aspose.Svg.Builder;            // PaintBuilder lives here

class PaintBuilderDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a solid‑red paint value
        string redPaint = new PaintBuilder()
                              .Color(Color.Red)   // solid colour
                              .Build();           // -> "rgb(255,0,0)"

        // 3. Create a rectangle and assign the paint to its fill attribute
        var rect = svgDoc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", redPaint);   // use the value from PaintBuilder

        // 4. Add the rectangle to the SVG root
        svgDoc.RootElement.AppendChild(rect);

        // 5. Save the SVG file
        svgDoc.Save("paintbuilder_demo.svg");
        Console.WriteLine("SVG saved – check paintbuilder_demo.svg");
    }
}
