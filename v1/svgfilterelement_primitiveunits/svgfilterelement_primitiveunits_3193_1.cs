using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <filter> element
        var filterBuilder = new SVGFilterElementBuilder(doc)
            // Set the coordinate system for filter primitives
            .PrimitiveUnits(CoordinateUnits.ObjectBoundingBox)   // or CoordinateUnits.UserSpaceOnUse
            .Width(200).Height(200)                             // optional size
            .X(0).Y(0);

        // 3. Add a simple primitive (feGaussianBlur) to the filter
        filterBuilder.GaussianBlur()
                     .StdDeviation(5, 5)
                     .Result("blur");

        // 4. Finish the filter and obtain the element
        SVGFilterElement filter = filterBuilder.Build();

        // 5. Add the filter to the document’s <defs>
        var defs = doc.CreateElementNS(SVGNamespace.SVG, "defs") as SVGDefsElement;
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 6. Create a rectangle that uses the filter
        var rect = doc.CreateElementNS(SVGNamespace.SVG, "rect") as SVGRectElement;
        rect.X.BaseVal.Value = 20;
        rect.Y.BaseVal.Value = 20;
        rect.Width.BaseVal.Value = 160;
        rect.Height.BaseVal.Value = 160;
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", $"url(#{filter.Id})");   // apply the filter
        doc.RootElement.AppendChild(rect);

        // 7. (Optional) Read back the primitiveUnits value
        Console.WriteLine($"primitiveUnits = {filter.PrimitiveUnits.BaseVal.Value}"); // 2 = objectBoundingBox

        // 8. Save the SVG
        doc.Save("filter_primitiveUnits.svg");
    }
}
