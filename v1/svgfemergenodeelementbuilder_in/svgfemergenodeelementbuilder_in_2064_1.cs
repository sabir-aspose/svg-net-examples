using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;          // for FilterInput enum

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a <filter> element.
        var filterBuilder = new SvgFilterElementBuilder()
                                .Id("myFilter");

        // 3. Build the <feMerge> container.
        var mergeBuilder = new SVGFEMergeElementBuilder();

        // 4. First merge node – use the source graphic.
        var mergeNode1 = new SVGFEMergeNodeElementBuilder()
                            .In(FilterInput.SourceGraphic);   // or .In("SourceGraphic")

        // 5. Second merge node – use the result of a previous primitive
        //    (for demonstration we reuse the same source graphic).
        var mergeNode2 = new SVGFEMergeNodeElementBuilder()
                            .In("SourceGraphic");

        // 6. Assemble the filter: add the merge nodes to <feMerge>,
        //    then add <feMerge> to the filter.
        mergeBuilder.AddNode(mergeNode1);
        mergeBuilder.AddNode(mergeNode2);
        filterBuilder.AddChild(mergeBuilder);

        // 7. Attach the filter to the document’s <defs> section.
        doc.RootElement.Defs.AddChild(filterBuilder);

        // 8. Apply the filter to a rectangle (just to have visible output).
        var rect = new SvgRectElementBuilder()
                       .X(10).Y(10).Width(200).Height(100)
                       .Fill("orange")
                       .Filter("url(#myFilter)")
                       .Build();
        doc.RootElement.AddChild(rect);

        // 9. Save the SVG.
        doc.Save("MergeNodeExample.svg");
        Console.WriteLine("SVG saved.");
    }
}
