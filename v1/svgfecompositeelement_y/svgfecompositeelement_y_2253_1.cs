using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // -------------------------------------------------
        // 1️⃣ Create a <mask> element (used only as a demo)
        // -------------------------------------------------
        var mask = (SVGMaskElement)doc.CreateElement("mask");
        root.AppendChild(mask);

        // -------------------------------------------------
        // 2️⃣ Access the Y property (SVGAnimatedLength)
        // -------------------------------------------------
        SVGAnimatedLength yAnim = mask.Y;               // get the animated length object
        SVGLength yBase = yAnim.BaseVal;                // the base (non‑animated) value

        // -------------------------------------------------
        // 3️⃣ Read the current value (defaults to 0)
        // -------------------------------------------------
        Console.WriteLine($"Original Y = {yBase.Value} {yBase.UnitType}");

        // -------------------------------------------------
        // 4️⃣ Change the Y offset to 30 px
        // -------------------------------------------------
        yBase.Value = 30;                               // numeric part
        yBase.UnitType = SVGUnitTypes.SVG_UNIT_TYPE_USERSPACEONUSE; // px (userSpaceOnUse)

        // -------------------------------------------------
        // 5️⃣ Save the modified SVG
        // -------------------------------------------------
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with updated mask Y = 30px");
    }
}
