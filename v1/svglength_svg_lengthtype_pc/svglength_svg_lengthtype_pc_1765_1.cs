using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.DataTypes;   // SVGLength lives here

class Program
{
    // Helper that converts the SVGLength type constant to its textual suffix.
    static string UnitSuffix(ushort type)
    {
        return type switch
        {
            SVGLength.SVG_LENGTHTYPE_PC => "pc",
            // other cases could be added here (px, mm, …)
            _ => string.Empty
        };
    }

    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Create a <rect> element.
        var rect = (SvgRectElement)doc.CreateElement("rect");

        // 3. Position the rectangle.
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");

        // 4. Use the PC constant to specify width/height in picas.
        ushort pc = SVGLength.SVG_LENGTHTYPE_PC;          // ← the constant we are interested in
        rect.SetAttribute("width",  $"5{UnitSuffix(pc)}"); // 5 pc
        rect.SetAttribute("height", $"3{UnitSuffix(pc)}"); // 3 pc

        // 5. Add the rectangle to the SVG root and save the file.
        doc.RootElement.AppendChild(rect);
        doc.Save("rectangle-picas.svg");

        Console.WriteLine("SVG file created – widths are expressed in picas (pc).");
    }
}
