using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var svgDoc = new SVGDocument();

        // 2. Build a <filter> element
        var filterBuilder = new SVGFilterElementBuilder()
                                .Id("myFilter")
                                .X("-20%")
                                .Y("-20%")
                                .Width("140%")
                                .Height("140%");

        // 3. Build an <feComposite> primitive
        //    - first input: SourceGraphic (default, set via In1)
        //    - second input: SourceAlpha (set via In2)
        var compositeBuilder = new SVGFECompositeElementBuilder()
                                   .Operator(FilterOperator.Arithmetic) // any operator you need
                                   .K1(0) .K2(0) .K3(0) .K4(1)          // example coefficients
                                   .In1("SourceGraphic")               // first input
                                   .In2("SourceAlpha");                // <-- sets the in2 attribute

        // 4. Add the <feComposite> to the <filter>
        filterBuilder.AddChild(compositeBuilder);

        // 5. Append the filter to the SVG <defs> section
        var defs = svgDoc.CreateElementNS(SVGNamespace.SVG, "defs");
        svgDoc.RootElement.AppendChild(defs);
        defs.AppendChild(filterBuilder.Build());

        // 6. Create a rectangle that uses the filter
        var rect = svgDoc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#myFilter)");
        svgDoc.RootElement.AppendChild(rect);

        // 7. Save the SVG (optional, just to see the result)
        svgDoc.Save("CompositeExample.svg");

        // 8. Read back the In2 value from the built element
        var feComposite = (SVGFECompositeElement)filterBuilder.Build()
                                    .GetElementsByTagName("feComposite")[0];
        Console.WriteLine("In2 attribute value: " + feComposite.In2.BaseVal);
    }
}
