using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var svgDoc = new SVGDocument();

        // 2. Build a filter that contains an <feMergeNode>
        var filterBuilder = new SVGFilterElementBuilder()
            .AddMergeNode(mergeNode =>                     // <feMergeNode>
                mergeNode.AddScript(script =>               // attach <script> to the node
                {
                    // Example: an inline ECMAScript block
                    script.Type("application/ecmascript")
                          .Content("console.log('feMergeNode script executed');");
                })
            );

        // 3. Append the filter to the document root
        svgDoc.RootElement().AddFilter(filterBuilder);

        // 4. Save the SVG (optional – just to see the result)
        svgDoc.Save("MergeNodeWithScript.svg");
    }
}
