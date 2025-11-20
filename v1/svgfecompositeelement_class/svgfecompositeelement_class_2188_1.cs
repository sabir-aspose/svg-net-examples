using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;   // contains SVGFECompositeElementBuilder

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var svgDoc = new SVGDocument();

        // 2. Create a <filter> element that will hold the primitive
        var filter = svgDoc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "myCompositeFilter");
        svgDoc.RootElement.AppendChild(filter);

        // 3. Build the <feComposite> element
        var compositeBuilder = new SVGFECompositeElementBuilder();

        // The builder itself does not expose attribute setters, so we obtain the
        // underlying element and set the attributes directly.
        var feComposite = compositeBuilder.Element as SVGFECompositeElement;
        feComposite.SetAttribute("in", "SourceGraphic");   // first input
        feComposite.SetAttribute("in2", "BackgroundImage"); // second input
        feComposite.SetAttribute("operator", "over");      // composition mode
        feComposite.SetAttribute("result", "composited");  // name for later use

        // 4. Append the built primitive to the filter definition
        filter.AppendChild(feComposite);

        // 5. (Optional) Apply the filter to a rectangle so we can see the effect
        var rect = svgDoc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#myCompositeFilter)");
        svgDoc.RootElement.AppendChild(rect);

        // 6. Save the SVG file
        svgDoc.Save("CompositeExample.svg");
        Console.WriteLine("SVG with <feComposite> saved.");
    }
}
