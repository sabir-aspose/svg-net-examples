using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document doc = new Document();

        // 2. Build a <set> element that changes the fill colour to red
        //    after 0 seconds and keeps it for 2 seconds.
        var setBuilder = new SVGSetElementBuilder()
            .Attribute("attributeName", "fill")   // which attribute to animate
            .Attribute("to", "red")               // value to set
            .Attribute("begin", "0s")             // when the animation starts
            .Attribute("dur", "2s");              // how long it lasts

        // 3. Create the element inside the document.
        SVGSetElement setElement = setBuilder.Build(doc);

        // 4. Attach the animation to a target shape (a simple rectangle here).
        var rectBuilder = new SVGRectElementBuilder()
            .Attribute("x", "10")
            .Attribute("y", "10")
            .Attribute("width", "100")
            .Attribute("height", "50")
            .Attribute("fill", "blue");   // initial colour

        SVGRectElement rect = rectBuilder.Build(doc);
        doc.RootElement.AppendChild(rect);      // add rectangle to <svg>
        rect.AppendChild(setElement);           // attach <set> to the rectangle

        // 5. Save the SVG file.
        doc.Save("AnimatedRect.svg");
    }
}
