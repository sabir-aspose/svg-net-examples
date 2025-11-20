using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace the path with your own file)
        var doc = new SvgDocument("sample.svg");

        // Get the root <svg> element
        Element root = doc.RootElement;

        // Retrieve all <rect> elements in document order
        HTMLCollection rects = root.GetElementsByTagName("rect");

        // How many <rect> elements were found
        Console.WriteLine($"Found {rects.Length} <rect> elements.");

        // Access the first rectangle using the indexer (HTMLCollection.Item)
        Element firstRect = rects[0];          // same as rects.Item(0)

        if (firstRect != null)
        {
            // Example: read an attribute of the first rectangle
            string width = firstRect.GetAttributeNS("", "width");
            Console.WriteLine($"First <rect> width = {width}");
        }

        // Iterate safely – the collection is live, so you can also use a for‑loop
        for (int i = 0; i < rects.Length; i++)
        {
            Element rect = rects[i];
            Console.WriteLine($"Rect #{i} id = {rect.GetAttributeNS("", "id")}");
        }
    }
}
