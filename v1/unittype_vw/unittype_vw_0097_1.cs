using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;          // Unit, UnitType, LengthOrAuto, etc.
using Aspose.Svg.Saving;           // SvgSaveOptions

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SvgDocument();

        // 2. Add a <rect> element.
        var rect = doc.CreateElement("rect");
        doc.Root.AppendChild(rect);

        // 3. Define width and height using the Vw unit.
        //    10vw  → 10 % of the viewport width.
        var width = new Unit(10, UnitType.Vw);
        var height = new Unit(5, UnitType.Vw);

        // 4. Apply the dimensions to the rectangle.
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", width.ToString());   // "10vw"
        rect.SetAttribute("height", height.ToString()); // "5vw"
        rect.SetAttribute("fill", "steelblue");

        // 5. Save the SVG – the rectangle will resize when the viewport width changes.
        var options = new SvgSaveOptions();
        doc.Save("viewport_width_example.svg", options);

        Console.WriteLine("SVG saved – rectangle uses 10vw × 5vw units.");
    }
}
