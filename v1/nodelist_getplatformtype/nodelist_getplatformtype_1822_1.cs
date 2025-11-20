using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Collections;    // NodeList

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Obtain a NodeList – all <rect> elements in the document
        //    (GetElementsByTagName returns a NodeList)
        NodeList rectList = svgDoc.RootElement.GetElementsByTagName("rect");

        // 3. Ask the collection for its ECMAScript platform type
        Type platformType = rectList.GetPlatformType();

        Console.WriteLine($"NodeList platform type: {platformType.FullName}");

        // 4. Iterate the nodes (uses NodeList.GetEnumerator internally)
        foreach (var node in rectList)
        {
            // NodeName is a property of the base Node class
            Console.WriteLine($"Node name: {node.NodeName}");
        }
    }
}
