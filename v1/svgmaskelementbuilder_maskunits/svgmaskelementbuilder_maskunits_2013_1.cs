using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a <mask> element.
        var maskBuilder = new SVGMaskElementBuilder()
            // Use the object's bounding box as the coordinate system for the mask itself.
            .MaskUnits(CoordinateUnits.ObjectBoundingBox)
            // (optional) also set the coordinate system for the mask's *content*.
            .MaskContentUnits(CoordinateUnits.UserSpaceOnUse);

        // 3. Add a simple rectangle to the mask (the mask content).
        //    The rectangle will be fully opaque (white) → fully visible area.
        var rect = new SVGRectElement(doc)
        {
            X = new SVGAnimatedLength("0"),
            Y = new SVGAnimatedLength("0"),
            Width = new SVGAnimatedLength("1"),
            Height = new SVGAnimatedLength("1"),
            Fill = new SVGPaint("white")
        };
        maskBuilder.AddChild(rect);          // Add the rectangle to the mask.

        // 4. Insert the mask into the document's <defs>.
        var defs = doc.Root.GetOrCreateDefs();
        var mask = maskBuilder.Build();      // Returns an SVGMaskElement.
        defs.AppendChild(mask);

        // 5. Create a shape that will use the mask.
        var circle = new SVGCircleElement(doc)
        {
            Cx = new SVGAnimatedLength("50"),
            Cy = new SVGAnimatedLength("50"),
            R = new SVGAnimatedLength("40"),
            Fill = new SVGPaint("red")
        };
        // Reference the mask by its generated ID.
        circle.SetAttribute("mask", $"url(#{mask.Id})");
        doc.Root.AppendChild(circle);

        // 6. Save the SVG.
        doc.Save("masked-circle.svg");
    }
}
