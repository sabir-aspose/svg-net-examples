using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom;                 // DOM classes
using Aspose.Svg.Dom.Svg;             // Specific SVG element types

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <pattern> element (it implements ISVGUnitTypes)
        var pattern = (SVGPatternElement)doc.CreateElement("pattern");

        // 3. Set the unit type – this property comes from ISVGUnitTypes
        //    The enum value is converted to its string representation
        pattern.PatternUnits = SVGUnitTypes.SVG_UNIT_TYPE_OBJECTBOUNDINGBOX.ToString();

        // 4. Add a simple rectangle inside the pattern so it is visible
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("width", "10");
        rect.SetAttribute("height", "10");
        rect.SetAttribute("fill", "red");
        pattern.AppendChild(rect);

        // 5. Append the pattern to the <defs> section of the document
        var defs = (SVGDefsElement)doc.CreateElement("defs");
        defs.AppendChild(pattern);
        doc.RootElement.AppendChild(defs);

        // 6. Save the SVG (optional – just to see the result)
        doc.Save("pattern_example.svg");

        Console.WriteLine("Pattern created with unit type: " +
                          pattern.PatternUnits);
    }
}
