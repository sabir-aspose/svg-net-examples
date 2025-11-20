using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Extensions;   // for ClipPath extension

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <clipPath> whose coordinate system is ObjectBoundingBox.
        var clipPathBuilder = new SVGClipPathElementBuilder()
                                 .ClipPathUnits(CoordinateUnits.ObjectBoundingBox)   // <-- sets clipPathUnits
                                 .AddUse(u => u.Circle(50, 50, 50));                // simple circular clip

        // 3. Append the constructed clipPath to <defs>.
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var clipPath = (SVGClipPathElement)defs.AppendChild(clipPathBuilder.Build());

        // 4. Create a rectangle that will be clipped.
        var rect = doc.RootElement.AppendChild(doc.CreateElement("rect"));
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "steelblue");

        // 5. Apply the clip‑path to the rectangle (using the builder extension).
        rect.ClipPath(cp => cp.ClipSourceId(clipPath.Id));

        // 6. Read back the ClipPathUnits value from the element.
        var units = clipPath.ClipPathUnits.BaseVal; // SVGAnimatedEnumeration.BaseVal
        Console.WriteLine($"clipPathUnits = {(units == (int)SVGUnitTypes.ObjectBoundingBox ? "ObjectBoundingBox" : "UserSpaceOnUse")}");

        // 7. Save the SVG.
        doc.Save("output.svg");
    }
}
