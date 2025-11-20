using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // SVGLength lives here

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element and its width attribute as SVGLength
        var svgRoot = (SVGSVGElement)doc.RootElement;
        SVGLength width = svgRoot.Width;   // width is an SVGLength object

        // 1️⃣ Read the current value in its original units (e.g. "10cm")
        Console.WriteLine($"Original width: {width.ValueAsString} " +
                          $"(valueInSpecifiedUnits = {width.ValueInSpecifiedUnits})");

        // 2️⃣ Change the numeric part while keeping the same unit (cm → 15cm)
        width.ValueInSpecifiedUnits = 15f;   // automatically updates Value and ValueAsString

        // 3️⃣ Optionally convert the unit to millimeters (cm → mm)
        width.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_MM);
        Console.WriteLine($"Converted width: {width.ValueAsString} " +
                          $"(valueInSpecifiedUnits = {width.ValueInSpecifiedUnits})");

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
