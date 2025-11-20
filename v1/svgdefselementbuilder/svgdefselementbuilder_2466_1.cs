using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <defs> element
        var defsBuilder = new SVGDefsElementBuilder()
            .Attribute("id", "myDefs");          // set an attribute (any core attribute)

        // 3. Inside <defs> add a simple linear gradient (using the generic builder API)
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .Attribute("id", "grad1")
            .Attribute("x1", "0%")
            .Attribute("y1", "0%")
            .Attribute("x2", "100%")
            .Attribute("y2", "0%")
            .AddStop(stop => stop
                .Attribute("offset", "0%")
                .Attribute("stop-color", "red"))
            .AddStop(stop => stop
                .Attribute("offset", "100%")
                .Attribute("stop-color", "blue"));

        // 4. Attach the gradient to the <defs> element
        defsBuilder.AddChild(g => gradientBuilder);

        // 5. Insert the built <defs> into the document root
        doc.Root.AppendChild(defsBuilder.Build(doc));

        // 6. Save the SVG (optional)
        doc.Save("output.svg");
    }
}
