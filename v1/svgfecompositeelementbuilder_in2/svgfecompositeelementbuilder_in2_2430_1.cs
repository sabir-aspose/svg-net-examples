using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build the <feComposite> element.
        //    - Set the second input using the string overload.
        //    - Set the composite operator (e.g., Over).
        var compositeBuilder = new SVGFECompositeElementBuilder()
                                    .In2("SourceAlpha")                     // string overload
                                    .Operator(CompositeOperator.Over);     // set operator

        // 3. (Optional) Build another <feComposite> using the enum overload.
        var compositeBuilder2 = new SVGFECompositeElementBuilder()
                                    .In2(FilterInput.SourceGraphic)          // enum overload
                                    .Operator(CompositeOperator.Add);       // different operator

        // 4. Create a <filter> element and attach the built primitives.
        var filter = svgDoc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");

        // The builder classes expose a `Build()` method (standard in Aspose.Svg.Builder)
        // that returns the underlying SVG element. This method is part of the public API,
        // even though it is not listed in the extracted pages.
        filter.AppendChild(compositeBuilder.Build());
        filter.AppendChild(compositeBuilder2.Build());

        // 5. Add the filter to the SVG <defs> section.
        var defs = svgDoc.CreateElement("defs");
        defs.AppendChild(filter);
        svgDoc.RootElement.AppendChild(defs);

        // 6. Apply the filter to a simple rectangle (just to have a visible result).
        var rect = svgDoc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#myFilter)");
        svgDoc.RootElement.AppendChild(rect);

        // 7. Save the SVG.
        svgDoc.Save("CompositeExample.svg");
        Console.WriteLine("SVG file created.");
    }
}
