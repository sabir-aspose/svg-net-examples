using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var svgPath = "sample.svg";
        Document doc = new Document(svgPath);

        // 1️⃣ Number of top‑level element children of the document (usually the <svg> root)
        int docChildCount = doc.ChildElementCount;
        Console.WriteLine($"Document has {docChildCount} child element(s).");

        // 2️⃣ If the document contains at least one child, inspect the first one
        if (docChildCount > 0)
        {
            // The Children collection holds all direct child nodes.
            // Cast the first child to Element – it will be an <svg> element in a normal file.
            Element firstElement = (Element)doc.Children[0];

            // Count the element children of that element (e.g., <g>, <path>, <rect>, …)
            int elementChildCount = firstElement.ChildElementCount;
            Console.WriteLine($"First child element (<{firstElement.NodeName}>) has {elementChildCount} child element(s).");
        }
    }
}
