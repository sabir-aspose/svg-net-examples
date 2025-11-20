using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;          // Numeric, UnitType
using Aspose.Svg.Dom;              // SvgDocument, SvgElement

class Program
{
    static void Main()
    {
        // Load a simple SVG that has a width attribute (e.g., <svg width="200px">…</svg>)
        var doc = new SvgDocument("sample.svg");

        // The root <svg> element
        SvgElement root = doc.RootElement;

        // The width attribute is stored as a Numeric object
        // (Aspose.SVG returns it as a Unit‑derived object, which inherits Numeric)
        var widthNumeric = root.GetAttribute("width") as Numeric;

        if (widthNumeric != null)
        {
            // 1️⃣ Raw value in the original unit (here it will be 200)
            double rawValue = widthNumeric.GetValue();

            // 2️⃣ Convert the value to an integer unit (no physical unit, just a number)
            double asInteger = widthNumeric.GetValue(UnitType.Integer);

            Console.WriteLine($"Width raw value   : {rawValue}");
            Console.WriteLine($"Width as integer  : {asInteger}");
        }
        else
        {
            Console.WriteLine("Width attribute could not be read as a Numeric value.");
        }
    }
}
