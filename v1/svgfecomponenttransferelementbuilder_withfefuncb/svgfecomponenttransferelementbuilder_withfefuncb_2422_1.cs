using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Add the root <svg> element (required for a valid SVG)
        var svgRoot = new SvgSvgElement(doc);
        doc.AppendChild(svgRoot);

        // 3. Create a <filter> element that will hold the component‑transfer
        var filter = new SvgFilterElement(doc);
        filter.SetAttribute("id", "blueTransfer");
        svgRoot.AppendChild(filter);

        // 4. Build the <feComponentTransfer> element
        var componentTransfer = new SVGFEComponentTransferElementBuilder()
            // 5. Configure the blue‑channel function (feFuncB)
            .WithFeFuncB(feFuncB =>
            {
                // Set the transfer type – here we use a linear function
                feFuncB.Attribute("type", "linear");
                // Slope of the linear function (amplitude)
                feFuncB.Attribute("slope", "0.5");
            })
            .BuildElement(doc);                     // materialise the element

        // 6. Append the built <feComponentTransfer> to the filter
        filter.AppendChild(componentTransfer);

        // 7. Apply the filter to a simple rectangle so we can see the effect
        var rect = new SvgRectElement(doc);
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "rgb(0,0,255)");   // pure blue
        rect.SetAttribute("filter", "url(#blueTransfer)");
        svgRoot.AppendChild(rect);

        // 8. Save the SVG
        doc.Save("ComponentTransferWithFeFuncB.svg");
    }
}
