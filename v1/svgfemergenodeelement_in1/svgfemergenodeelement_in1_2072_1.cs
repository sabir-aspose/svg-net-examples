using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter with <feMerge> / <feMergeNode>
        var doc = new Document("sample.svg");

        // Find the first <filter> element (you can use a more precise selector if needed)
        var filter = (SVGFilterElement)doc.RootElement.GetElementsByTagName("filter")[0];

        // Inside the filter, get the first <feMerge> element
        var merge = (SVGFEMergeElement)filter.GetElementsByTagName("feMerge")[0];

        // And the first <feMergeNode> element
        var mergeNode = (SVGFEMergeNodeElement)merge.GetElementsByTagName("feMergeNode")[0];

        // Read the value of the “in” attribute via the In1 property
        // In1 is an SVGAnimatedString – its string representation holds the attribute value
        string inputSource = mergeNode.In1.ToString();

        Console.WriteLine($"The <feMergeNode> uses input: {inputSource}");
    }
}
