using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace the path with your own file)
        var doc = new SvgDocument("sample.svg");

        // ------------------------------------------------------------
        // 1️⃣  Evaluate an XPath that returns a node‑snapshot.
        //    The Evaluate method and XPathResultType are part of the
        //    Aspose.Svg.Dom.XPath namespace (already referenced above).
        // ------------------------------------------------------------
        IXPathResult result = doc.Evaluate(
            "//rect",                     // XPath expression
            null,                         // context node (null = document root)
            XPathResultType.OrderedNodeSnapshot);

        // ------------------------------------------------------------
        // 2️⃣  Use SnapshotLength to know how many <rect> elements were found.
        // ------------------------------------------------------------
        int count = result.SnapshotLength;   // <-- the property we are explaining
        Console.WriteLine($"Found {count} <rect> elements:");

        // ------------------------------------------------------------
        // 3️⃣  Iterate through the snapshot with SnapshotItem(index).
        // ------------------------------------------------------------
        for (int i = 0; i < count; i++)
        {
            // Each item is a Node (usually an Element)
            Node node = result.SnapshotItem(i);
            if (node is Element elem)
            {
                // Example: print the value of the "id" attribute, if present
                string id = elem.GetAttribute("id");
                Console.WriteLine($"  rect[{i}] id = '{id}'");
            }
        }
    }
}
