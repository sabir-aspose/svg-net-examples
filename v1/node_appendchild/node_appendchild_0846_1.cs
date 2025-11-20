using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class AppendChildDemo
{
    static void Main()
    {
        // Load an existing SVG file (or create a new empty document)
        var doc = new SVGDocument("input.svg");

        // Get the root <svg> element – it is a Node
        Node root = doc.RootElement;

        // Create a new <circle> element
        var circle = doc.CreateElement("circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        circle.SetAttribute("fill", "orange");

        // Append the circle as the last child of the root <svg>
        root.AppendChild(circle);

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Circle appended and file saved.");
    }
}
