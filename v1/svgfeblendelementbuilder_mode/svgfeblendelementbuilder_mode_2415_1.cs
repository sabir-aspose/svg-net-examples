using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;   // for BlendMode enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Start building a <filter> element
        var filterBuilder = new SVGFilterElementBuilder()
                                .Id("myBlendFilter");   // give the filter an id

        // 3. Build an <feBlend> primitive and set its blending mode
        var blendBuilder = new SVGFEBlendElementBuilder()
                               .In("SourceGraphic")   // first input
                               .In2("BackgroundImage")// second input
                               .Mode(BlendMode.Multiply); // <-- the call you asked about

        // 4. Add the <feBlend> to the filter
        filterBuilder.AddChild(blendBuilder);

        // 5. Append the filter to the SVG document’s <defs> section
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 6. Apply the filter to a simple rectangle so we can see the effect
        var rectBuilder = new SVGRectElementBuilder()
                              .X(10).Y(10).Width(200).Height(100)
                              .Fill("red")
                              .Filter("url(#myBlendFilter)"); // use the filter

        doc.RootElement.AppendChild(rectBuilder.Build());

        // 7. Save the SVG
        doc.Save("BlendExample.svg");
        Console.WriteLine("SVG with feBlend saved.");
    }
}
