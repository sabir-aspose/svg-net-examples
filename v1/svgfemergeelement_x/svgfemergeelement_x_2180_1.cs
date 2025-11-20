using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Create a filter element ( <filter id="myFilter"> )
        var filter = doc.CreateElement<SVGFilterElement>();
        filter.SetAttribute("id", "myFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Build an <feMerge> element with two <feMergeNode> children
        var mergeBuilder = new SVGFEMergeElementBuilder()
                               .AddMergeNode()   // first merge node (defaults to the source graphic)
                               .AddMergeNode();  // second merge node (you could set a different input)

        // 4. Convert the builder into a concrete SVGFEMergeElement and add it to the filter
        SVGFEMergeElement merge = mergeBuilder.Build();
        filter.AppendChild(merge);

        // 5. Apply the filter to a rectangle so we can see the result
        var rect = doc.CreateElement<SVGRectElement>();
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#myFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("MergeFilterExample.svg");
        Console.WriteLine("SVG with <feMerge> saved.");
    }
}
