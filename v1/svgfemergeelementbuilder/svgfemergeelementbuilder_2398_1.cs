using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <filter> element that will contain the <feMerge>.
        var filterBuilder = new SVGFilterElementBuilder()
            .Attribute("id", "myFilter")
            .Attribute("x", "0")
            .Attribute("y", "0")
            .Attribute("width", "200%")
            .Attribute("height", "200%");

        // 3. Build the <feMerge> element.
        var mergeBuilder = new SVGFEMergeElementBuilder()
            // a) Add the first merge node (normally you would configure it,
            //    but an empty lambda is enough for the builder to create the node).
            .AddMergeNode(node => { })
            // b) Add a second merge node.
            .AddMergeNode(node => { })
            // c) (optional) attach a script to the <feMerge>.
            .AddScript(script => script
                .Attribute("type", "application/ecmascript")
                .Attribute("href", "merge-script.js"))
            // d) set a custom attribute just to show the API.
            .Attribute("result", "mergedResult");

        // 4. Materialise the <feMerge> and add it to the filter.
        var mergeElement = mergeBuilder.Build(doc);
        filterBuilder.AddChild(mergeElement);

        // 5. Add the filter to the SVG root.
        var svgRoot = doc.RootElement;
        svgRoot.AddChild(filterBuilder.Build(doc));

        // 6. (Optional) apply the filter to a rectangle so the file is visible.
        var rectBuilder = new SVGRectElementBuilder()
            .Attribute("x", "10")
            .Attribute("y", "10")
            .Attribute("width", "180")
            .Attribute("height", "180")
            .Attribute("fill", "orange")
            .Attribute("filter", "url(#myFilter)");
        svgRoot.AddChild(rectBuilder.Build(doc));

        // 7. Save the SVG.
        doc.Save("feMerge_example.svg");
        Console.WriteLine("SVG with <feMerge> created.");
    }
}
