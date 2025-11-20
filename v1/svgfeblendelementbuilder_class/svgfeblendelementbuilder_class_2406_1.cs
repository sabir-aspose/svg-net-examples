using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;          // for Document, SVGElement, etc.
using Aspose.Svg.Dom.Filters; // for FilterInput enum (if available)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feBlend> element that multiplies two inputs.
        var feBlend = new SVGFEBlendElementBuilder()
            // set the blend mode (multiply, screen, overlay, …)
            .Attribute("mode", "multiply")
            // first input – default is "SourceGraphic", we leave it unchanged
            // second input – blend with the result of a previous filter primitive
            .In2(FilterInput.SourceGraphic)          // <-- confirmed method
            // optional: give the result a name for later use
            .Attribute("result", "blended")
            // materialise the element inside the document
            .Build(doc);                              // <-- confirmed method

        // 3. Put the <feBlend> into a <filter> element (builder not shown here)
        //    and attach the filter to a rectangle so we can see the effect.
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "myFilter");
        filter.AppendChild(feBlend);
        doc.RootElement.AppendChild(filter);

        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#myFilter)");
        doc.RootElement.AppendChild(rect);

        // 4. Save the SVG.
        doc.Save("BlendExample.svg");
    }
}
