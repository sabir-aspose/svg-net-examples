using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class FeCompositeAtopDemo
{
    static void Main()
    {
        // 1. Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a filter definition
        var filter = new SVGFilterElement(doc);
        filter.Id = "myFilter";

        // 3. Build an <feComposite> primitive with the "atop" operator
        var feComposite = new SVGFECompositeElementBuilder(doc)
                              .In1("SourceGraphic")   // first input
                              .In2("BackgroundImage") // second input
                              .Operator(CompositeOperator.At)   // ← uses the ATOP operator
                              .Result("compResult")
                              .Build();

        // 4. Add the primitive to the filter
        filter.AppendChild(feComposite);
        root.AppendChild(filter);

        // 5. Apply the filter to a rectangle (any SVG element)
        var rect = new SVGRectElement(doc)
        {
            X = 10, Y = 10, Width = 200, Height = 100,
            Fill = new SVGPaint("red")
        };
        rect.SetAttribute("filter", "url(#myFilter)");
        root.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("FeComposite_Atop.svg");
        Console.WriteLine("SVG with feComposite(atop) saved.");
    }
}
