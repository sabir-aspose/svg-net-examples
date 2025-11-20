using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a rectangle with a width attribute.
        var doc = new SVGDocument("input.svg");

        // Find the first <rect> element.
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // The width attribute is exposed as an SVGLength object.
        SVGLength width = rect.Width.BaseVal;

        // 1️⃣ Read the current value as a string (e.g., "200px").
        Console.WriteLine($"Original width: {width.ValueAsString}");

        // 2️⃣ Change the width using the string representation.
        //    The library parses the string, updates Value, ValueInSpecifiedUnits and UnitType.
        width.ValueAsString = "150mm";

        // 3️⃣ Verify the numeric values after the change.
        Console.WriteLine($"New numeric value (user units): {width.Value}");
        Console.WriteLine($"New value in specified units: {width.ValueInSpecifiedUnits}");
        Console.WriteLine($"New width as string: {width.ValueAsString}");

        // Save the modified SVG.
        doc.Save("output.svg");
    }
}
