using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to the root.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        doc.RootElement.AppendChild(filter);

        // 3. Create the <feMerge> element.
        var feMerge = new SVGFEMergeElement();

        // 4. Append the <feMerge> to the filter.
        filter.AppendChild(feMerge);

        // 5. (Optional) inspect the newly created element.
        Console.WriteLine($"Child element count: {feMerge.ChildElementCount}");
        Console.WriteLine($"Base URI: {feMerge.BaseURI}");

        // 6. List any attributes that exist (none by default).
        foreach (var attr in feMerge.Attributes)
            Console.WriteLine($"{attr.Name} = {attr.Value}");
    }
}
