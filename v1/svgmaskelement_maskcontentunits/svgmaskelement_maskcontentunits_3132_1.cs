using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <mask> element
        var maskBuilder = new MaskBuilder()
            .Id("myMask")
            // Use objectBoundingBox for the mask’s *content* coordinates
            .MaskContentUnits(CoordinateUnits.ObjectBoundingBox)
            // Simple rectangle that will act as the mask (white = opaque)
            .AddRectangle(0, 0, 1, 1, fill: "white");

        // 3. Append the mask to <defs>
        var defs = doc.CreateElementNS(SVGNamespace.SVG, "defs");
        defs.AppendChild(maskBuilder.Build());
        doc.RootElement.AppendChild(defs);

        // 4. Create a red circle that will be masked
        var circle = doc.CreateElementNS(SVGNamespace.SVG, "circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        circle.SetAttribute("fill", "red");
        // Apply the mask we just created
        circle.SetAttribute("mask", "url(#myMask)");
        doc.RootElement.AppendChild(circle);

        // 5. Save the SVG
        doc.Save("MaskContentUnitsExample.svg");
        Console.WriteLine("SVG saved.");
    }
}
