using Aspose.Svg;
using Aspose.Svg.Builder;          // contains SVGFilterElementBuilder
using Aspose.Svg.Dom;              // SVGDocument, SVGFilterElement, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <filter> element.
        var filterBuilder = new SVGFilterElementBuilder()
            // The filter’s geometry (x, y, width, height) is expressed
            // relative to the target object's bounding box.
            .FilterUnits(CoordinateUnits.ObjectBoundingBox)
            // The primitives inside the filter use the document’s user‑space.
            .PrimitiveUnits(CoordinateUnits.UserSpaceOnUse);

        // 3. Obtain the built filter element.
        SVGFilterElement filter = filterBuilder.Build();

        // 4. Give the filter an id so it can be referenced.
        filter.Id = "myFilter";

        // 5. Add the filter to the <defs> section of the SVG.
        var defs = doc.RootElement.GetOrCreateDefs();
        defs.AppendChild(filter);

        // 6. Apply the filter to a simple rectangle.
        var rect = new SVGRectElement(doc);
        rect.X.BaseVal.Value = 10;
        rect.Y.BaseVal.Value = 10;
        rect.Width.BaseVal.Value = 80;
        rect.Height.BaseVal.Value = 80;
        rect.Fill.BaseVal.Value = "orange";
        rect.SetAttribute("filter", "url(#myFilter)");
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG.
        doc.Save("filter-units-example.svg");
    }
}
