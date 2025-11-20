using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element (the container for filter primitives)
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "mergeFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Create the <feMerge> primitive that will hold the merge nodes
        var feMerge = (SVGFEMergeElement)doc.CreateElement("feMerge");
        filter.AppendChild(feMerge);

        // 4. Create the first <feMergeNode> – it will use the graphic itself
        var mergeNode1 = (SVGFEMergeNodeElement)doc.CreateElement("feMergeNode");
        mergeNode1.SetAttribute("in", "SourceGraphic");   // which input to merge
        feMerge.AppendChild(mergeNode1);

        // 5. Create the second <feMergeNode> – it will use the result of a previous primitive
        var mergeNode2 = (SVGFEMergeNodeElement)doc.CreateElement("feMergeNode");
        mergeNode2.SetAttribute("in", "BackgroundImage");
        feMerge.AppendChild(mergeNode2);

        // 6. Inspect an attribute via the Attributes collection (read‑only view)
        Console.WriteLine($"First node input: {mergeNode1.Attributes["in"]?.Value}");

        // 7. Save the SVG (optional – just to see the generated markup)
        doc.Save("merged.svg");
    }
}
