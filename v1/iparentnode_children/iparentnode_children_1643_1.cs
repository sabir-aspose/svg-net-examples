using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element implements IParentNode
        IParentNode root = doc.RootElement;

        Console.WriteLine($"Root has {root.ChildElementCount} element children.");

        // Enumerate the direct child elements
        foreach (Element child in root.Children)
        {
            // Print the tag name (e.g., "rect", "circle", "g", …)
            Console.WriteLine($"Child element: <{child.TagName}>");
        }

        // Example: add a new <circle> as the last child
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        circle.SetAttribute("fill", "red");

        // AppendChild is defined on Node (inherited by Element)
        root.AppendChild(circle);

        Console.WriteLine("\nAfter adding a circle:");
        foreach (Element child in root.Children)
            Console.WriteLine($"- <{child.TagName}>");

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
