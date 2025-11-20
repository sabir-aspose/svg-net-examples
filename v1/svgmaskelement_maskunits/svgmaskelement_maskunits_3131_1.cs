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
        var maskBuilder = new SVGMaskElementBuilder()
            // Use the object's bounding box as the coordinate system for the mask itself
            .MaskUnits(CoordinateUnits.ObjectBoundingBox)
            // The content of the mask (the shapes inside) uses user‑space coordinates
            .MaskContentUnits(CoordinateUnits.UserSpaceOnUse);

        // 3. Obtain the concrete SVGMaskElement instance
        SVGMaskElement mask = (SVGMaskElement)maskBuilder.Build();

        // 4. Add a simple rectangle to the mask (the visible part of the mask)
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.X.BaseVal.Value = 0;
        rect.Y.BaseVal.Value = 0;
        rect.Width.BaseVal.Value = 100;
        rect.Height.BaseVal.Value = 100;
        rect.Fill.BaseVal.Value = "white";
        mask.AppendChild(rect);

        // 5. Put the mask into <defs>
        var defs = (SVGDefsElement)doc.RootElement.AppendChild(doc.CreateElement("defs"));
        defs.AppendChild(mask);

        // 6. Create a shape that will use the mask
        var circle = (SVGCircleElement)doc.CreateElement("circle");
        circle.Cx.BaseVal.Value = 50;
        circle.Cy.BaseVal.Value = 50;
        circle.R.BaseVal.Value = 40;
        circle.Fill.BaseVal.Value = "red";
        // Reference the mask by its id (the builder automatically gives it an id)
        circle.SetAttribute("mask", $"url(#{mask.Id})");
        doc.RootElement.AppendChild(circle);

        // 7. Read back the maskUnits value
        Console.WriteLine($"maskUnits = {mask.MaskUnits.BaseVal.Value}"); // 0 = userSpaceOnUse, 2 = objectBoundingBox

        // 8. Save the SVG (optional)
        doc.Save("masked-circle.svg");
    }
}
