using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builders for SVG elements
using Aspose.Svg.Dom;              // DOM interfaces (SVGDocument, etc.)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <defs> element
        var defsBuilder = new SVGDefsElementBuilder();   // builder for <defs>
        // (the builder already creates an empty SVGDefsElement internally)

        // 3. Inside <defs> add a simple <symbol> that draws a red circle
        var symbolBuilder = new SVGSymbolElementBuilder()
                                .SetId("myCircle");               // set id attribute
        symbolBuilder.AddChild(
            new SVGCircleElementBuilder()
                .SetCx(50).SetCy(50).SetR(40)
                .SetFill("red")
        );

        // Append the <symbol> to the <defs> builder
        defsBuilder.AddChild(symbolBuilder);

        // 4. Build the <defs> element and attach it to the document root
        var defsElement = defsBuilder.Build();          // returns SVGDefsElement
        doc.RootElement.AppendChild(defsElement);

        // 5. Use the defined symbol somewhere in the SVG
        var useBuilder = new SVGUseElementBuilder()
                            .SetHref("#myCircle")          // reference the symbol
                            .SetX(10).SetY(10);
        doc.RootElement.AppendChild(useBuilder.Build());

        // 6. Save the SVG file
        doc.Save("output.svg");
    }
}
