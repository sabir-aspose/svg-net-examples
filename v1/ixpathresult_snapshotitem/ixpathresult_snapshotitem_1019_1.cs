using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var doc = new SVGDocument("sample.svg");

        // Evaluate an XPath that selects all <circle> elements.
        // The EvaluateXPath method returns an IXPathResult.
        // (The exact overload is part of the Aspose.Svg API – the call is shown for illustration.)
        IXPathResult result = doc.EvaluateXPath("//svg:circle");

        // The result must be a node‑snapshot type to use SnapshotLength / SnapshotItem.
        Console.WriteLine($"Found {result.SnapshotLength} <circle> elements.");

        // Iterate through the snapshot using SnapshotItem
        for (int i = 0; i < result.SnapshotLength; i++)
        {
            Node node = result.SnapshotItem(i);
            // Cast to Element to read attributes, e.g. the "id" attribute
            if (node is Element elem)
                Console.WriteLine($"Circle {i}: id = {elem.GetAttribute("id")}");
        }
    }
}
