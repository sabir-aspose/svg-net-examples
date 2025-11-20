using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a filter that will hold the drop‑shadow primitive
        var filter = new SVGFilterElement(doc)
        {
            Id = "myDropShadow"
        };
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feDropShadow> element
        var dropShadow = new SVGFEDropShadowElementBuilder()
            .Attribute("dx", "4")                 // horizontal offset
            .Attribute("dy", "4")                 // vertical offset
            .Attribute("stdDeviation", "2")       // blur radius
            .Attribute("flood-color", "black")   // shadow colour
            .Build(doc);                          // create the concrete element

        // 4. Add the primitive to the filter
        filter.AppendChild(dropShadow);

        // 5. Create a shape and apply the filter
        var rect = new SVGRectElement(doc)
        {
            X = new SVGLength(20),
            Y = new SVGLength(20),
            Width = new SVGLength(120),
            Height = new SVGLength(80),
            Fill = new SVGPaint("tomato"),
            Filter = new SVGAnimatedString("url(#myDropShadow)")
        };
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("DropShadowExample.svg");
    }
}
