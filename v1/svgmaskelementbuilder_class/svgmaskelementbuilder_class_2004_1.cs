using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <mask> element.
        var mask = new SVGMaskElementBuilder()
            .Attribute("id", "myMask")                 // reference name
            .Attribute("maskUnits", "userSpaceOnUse") // use absolute coordinates
            .Attribute("x", "0")
            .Attribute("y", "0")
            .Attribute("width", "200")
            .Attribute("height", "200")
            .Build(doc);                               // creates the SVGMaskElement

        // 3. (Optional) add a simple rectangle inside the mask.
        //    The rectangle will be the visible part of the mask.
        var rect = new SVGRectElementBuilder()
            .Attribute("x", "0")
            .Attribute("y", "0")
            .Attribute("width", "200")
            .Attribute("height", "200")
            .Attribute("fill", "white")               // white = fully opaque in mask
            .Build(doc);

        // Append the rectangle to the mask's child collection.
        mask.AppendChild(rect);

        // 4. Add the mask to the document's <defs> section.
        doc.RootElement.AppendChild(mask);

        // 5. Create a shape that uses the mask.
        var circle = new SVGCircleElementBuilder()
            .Attribute("cx", "100")
            .Attribute("cy", "100")
            .Attribute("r",  "80")
            .Attribute("fill", "red")
            .Attribute("mask", "url(#myMask)")        // apply the mask
            .Build(doc);
        doc.RootElement.AppendChild(circle);

        // 6. Save the SVG.
        doc.Save("masked.svg");
    }
}
