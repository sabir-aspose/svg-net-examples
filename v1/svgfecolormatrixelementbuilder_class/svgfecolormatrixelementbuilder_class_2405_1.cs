using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document that will host the filter.
        var doc = new Document();

        // 2. Build a <feColorMatrix> that performs a hue‑rotate of 45°.
        var feColorMatrix = new SVGFEColorMatrixElementBuilder()
            .TypeAndValues(ColorMatrixOperation.HueRotate, 45)   // set type & values
            .Attribute("in", "SourceGraphic")                    // optional extra attribute
            .Build(doc);                                         // create the element

        // 3. (Optional) put the primitive into a <filter> element.
        var filter = new SVGFilterElementBuilder()
            .Attribute("id", "myFilter")
            .AddChild(feColorMatrix)   // AddChild is inherited from SVGElementBuilder<T>
            .Build(doc);

        // 4. Attach the filter to a rectangle so we can see the effect.
        var rect = new SVGRectElementBuilder()
            .Attribute("x", "10")
            .Attribute("y", "10")
            .Attribute("width", "200")
            .Attribute("height", "100")
            .Attribute("fill", "orange")
            .Attribute("filter", "url(#myFilter)")
            .Build(doc);

        // 5. Save the SVG.
        doc.Save("feColorMatrix_example.svg");
    }
}
