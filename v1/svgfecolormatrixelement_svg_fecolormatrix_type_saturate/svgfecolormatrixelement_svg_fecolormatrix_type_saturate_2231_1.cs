using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class SaturateFilterDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains an <feColorMatrix> with type="saturate"
        var filter = new SVGFilterElement(doc);
        filter.Id = "satFilter";

        //   a) Create the feColorMatrix element via the builder
        var cmBuilder = new SVGFEColorMatrixElementBuilder(doc);
        //   b) Set type = saturate and the saturation factor (e.g., 0.3 = 30% of original)
        cmBuilder.TypeAndValues(ColorMatrixOperation.Saturate, 0.3);

        //   c) Append the built element to the filter
        filter.AppendChild(cmBuilder.Element);

        // 3. Add the filter to the <defs> section of the SVG
        var defs = doc.CreateElementNS(SVGDocument.SVG_NAMESPACE, "defs");
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 4. Create a rectangle that will use the filter
        var rect = doc.CreateElementNS(SVGDocument.SVG_NAMESPACE, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "orange");
        // Apply the filter by referencing its id
        rect.SetAttribute("filter", "url(#satFilter)");

        doc.RootElement.AppendChild(rect);

        // 5. Save the result
        doc.Save("saturate_example.svg");
        Console.WriteLine("SVG with saturate filter saved.");
    }
}
