using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Start building a filter element
        var filter = new SVGFilterElementBuilder()
            .AddScript(script => script
                .SetContent("/* optional filter‑level script */"));

        // 3. Add a flood primitive – this will be the source for the merge
        filter.AddFeFlood(floodColor: System.Drawing.Color.Red, result: "redFlood");

        // 4. Build the <feMerge> primitive and add two merge nodes
        var merge = new SVGFEMergeElementBuilder()
            .AddMergeNode(node => node
                .SetAttribute("in", "redFlood"))          // first input
            .AddMergeNode(node => node
                .SetAttribute("in", "SourceGraphic"));    // second input (the original graphic)

        // 5. Attach the merge primitive to the filter
        filter.AddChild(merge);

        // 6. Append the filter to the SVG document’s <defs> section
        doc.RootElement.AppendChild(filter.Build());

        // 7. Apply the filter to a simple rectangle (just to have something visible)
        var rect = new SVGRectElementBuilder()
            .SetAttribute("x", "10")
            .SetAttribute("y", "10")
            .SetAttribute("width", "200")
            .SetAttribute("height", "100")
            .SetAttribute("fill", "blue")
            .SetAttribute("filter", $"url(#{filter.Id})");   // reference the filter

        doc.RootElement.AppendChild(rect.Build());

        // 8. Save the SVG
        doc.Save("MergeExample.svg");
    }
}
