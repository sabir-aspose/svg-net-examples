using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document that will host the filter.
        var doc = new SVGDocument();

        // 2. Build an <feComponentTransfer> element and configure the green channel.
        var componentTransfer = new SVGFEComponentTransferElementBuilder()
            .WithFeFuncG(g =>                     // configure <feFuncG>
            {
                // The transfer function type – here a simple linear mapping.
                g.Attribute("type", "linear");
                // Multiply the input green value by 0.5 (makes it darker).
                g.Attribute("slope", "0.5");
                // Add a constant offset of 0.1.
                g.Attribute("intercept", "0.1");
            })
            .Build(doc);                         // create the actual SVGFEComponentTransferElement

        // 3. Attach the filter primitive to a <filter> element (required by SVG).
        var filter = new SVGFilterElementBuilder()
            .Attribute("id", "myTransfer")
            .AddPrimitive(componentTransfer)     // add the <feComponentTransfer> we just built
            .Build(doc);

        // 4. Apply the filter to a simple rectangle so we can see the effect.
        var rect = new SVGRectElementBuilder()
            .Attribute("x", "10")
            .Attribute("y", "10")
            .Attribute("width", "100")
            .Attribute("height", "100")
            .Attribute("fill", "green")
            .Attribute("filter", "url(#myTransfer)")
            .Build(doc);

        // 5. Append everything to the root <svg> element.
        doc.RootElement.AppendChild(filter);
        doc.RootElement.AppendChild(rect);

        // 6. Save the result (optional – just to verify the output).
        doc.Save("ComponentTransferWithFeFuncG.svg");
    }
}
