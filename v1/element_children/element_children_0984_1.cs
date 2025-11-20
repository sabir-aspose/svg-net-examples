using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new Document("sample.svg");

        // The root <svg> element
        Element root = doc.RootElement;

        // Get the collection of direct child elements
        HTMLCollection children = root.Children;

        Console.WriteLine($"Root has {children.Count} child element(s).");

        // Iterate through the children and print their tag names
        for (int i = 0; i < children.Count; i++)
        {
            // Each item in the collection is an Element
            Element child = (Element)children[i];
            Console.WriteLine($"Child {i}: <{child.TagName}>");
        }
    }
}
