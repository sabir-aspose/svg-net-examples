using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;          // SVGElement, SVGRectElement, etc.

class RectBuilder : SVGElementBuilder<SVGRectElement>
{
    // No extra code is required – the base class already implements
    // IAttributeSetter, Configurations and BuildElement().
}

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (the context for the element).
        var doc = new Document();

        // 2. Build a <rect> element with a few attributes.
        var rectBuilder = new RectBuilder()
            .Attribute("x",      "10")
            .Attribute("y",      "20")
            .Attribute("width",  "120")
            .Attribute("height", "80")
            .Attribute("fill",   "steelblue");

        // 3. Build the element inside the document.
        SVGElement rect = rectBuilder.BuildElement(doc);

        // 4. Add the element to the root <svg>.
        doc.RootElement.AppendChild(rect);

        // 5. Save the result.
        doc.Save("rectangle.svg");
    }
}
