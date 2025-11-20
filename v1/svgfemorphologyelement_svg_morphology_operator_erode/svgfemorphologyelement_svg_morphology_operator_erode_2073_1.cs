using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a filter that will erode the graphic
        var filter = new SVGFilterElement(doc);
        filter.Id = "erodeFilter";

        // 3. Build the <feMorphology> primitive
        var morphology = new SVGFEMorphologyElementBuilder()
            .Operator(MorphologyOperator.Erode)   // <-- uses the “erode” operator
            .Radius(2.0)                           // radius of the erosion
            .Build();

        // 4. Add the primitive to the filter
        filter.AppendChild(morphology);

        // 5. Add the filter to the document’s <defs>
        var defs = new SVGDefsElement(doc);
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 6. Create a simple shape (a red circle) and apply the filter
        var circle = new SVGCircleElement(doc)
        {
            Cx = new SVGAnimatedLength(50),
            Cy = new SVGAnimatedLength(50),
            R  = new SVGAnimatedLength(40),
            Fill = new SVGAnimatedPaint("red")
        };
        circle.SetAttribute("filter", "url(#erodeFilter)");
        doc.RootElement.AppendChild(circle);

        // 7. Save the result
        doc.Save("erode_example.svg");
    }
}
