using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;   // for SVGAnimatedLength

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <mask> element (the builder lets us set other attributes)
        var maskBuilder = new SVGMaskElementBuilder()
                              .MaskContentUnits(CoordinateUnits.UserSpaceOnUse); // any attribute you need

        // 3. Build the mask and add it to the document
        SVGMaskElement mask = maskBuilder.Build();
        doc.RootElement.AppendChild(mask);

        // 4. Read the X coordinate of the mask
        SVGAnimatedLength x = mask.X;               // ← the property we are interested in
        Console.WriteLine($"Mask X attribute: {x}"); // SVGAnimatedLength overrides ToString()
    }
}
