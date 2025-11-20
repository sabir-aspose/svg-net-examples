using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build an <feMerge> filter with two merge nodes.
        var mergeBuilder = new SVGFEMergeElementBuilder()
            // First node – merges the original graphic.
            .AddMergeNode(node =>
            {
                // The node builder inherits the attribute‑setter interface,
                // so we can set the required “in” attribute.
                node.Attribute("in", "SourceGraphic");
            })
            // Second node – merges the result of a previous filter primitive
            // (for demo we reuse the same source; in real use it could be another result).
            .AddMergeNode(node =>
            {
                node.Attribute("in", "SourceAlpha");
            });

        // 3. Build the <feMerge> element inside the document.
        var feMerge = mergeBuilder.Build(doc);

        // 4. Wrap the merge element in a <filter> element.
        var filterBuilder = new SVGFilterElementBuilder()
            .AddMergeNode(_ => { })   // not needed here; we already have the merge element
            .AddScript(script => { }); // placeholder – shows that other extensions are possible

        // Directly add the built <feMerge> to the filter element.
        var filter = new SVGFilterElementBuilder()
            .AddMergeNode(_ => { })   // we could add more nodes if required
            .Build(doc);
        filter.AppendChild(feMerge);

        // 5. Attach the filter to the root <svg> element.
        doc.RootElement.AppendChild(filter);

        // 6. Save the SVG file.
        doc.Save("merge-example.svg");
    }
}
