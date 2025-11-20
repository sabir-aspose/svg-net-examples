using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (the root <svg> element is added automatically)
        Document doc = new Document();

        // 2. Build a <feMerge> element with two merge nodes
        var mergeBuilder = new SVGFEMergeElementBuilder()
            // optional attribute on the <feMerge> itself
            .Attribute("id", "myMerge")
            // first node – merge the original graphic
            .AddMergeNode(node => node.Attribute("in", "SourceGraphic"))
            // second node – merge the background image (or any other source)
            .AddMergeNode(node => node.Attribute("in", "BackgroundImage"));

        // 3. Materialise the element inside the document
        SVGFEMergeElement mergeElement = mergeBuilder.Build(doc);

        // 4. (Optional) attach the <feMerge> to a <filter> and use the filter on a shape.
        //    Here we keep the example short – we only demonstrate the builder itself.
        //    In a real scenario you would add the filter to the <defs> section and
        //    reference it from a graphic element.

        // Save the SVG just to see the result (not required for the builder itself)
        doc.Save("feMerge_example.svg");
    }
}
