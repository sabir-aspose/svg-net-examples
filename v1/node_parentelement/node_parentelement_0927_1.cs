using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");   // <-- your SVG file

        // Find a specific element, e.g. the first <circle>
        Element circle = doc.RootElement.GetElementsByTagName("circle")[0];

        // Get its parent element (should be a <g> or the root <svg>)
        Element parent = circle.ParentElement;

        if (parent != null)
        {
            Console.WriteLine($"Parent tag: {parent.NodeName}");
            // Example: change an attribute on the parent
            parent.SetAttribute("stroke", "red");
        }
        else
        {
            Console.WriteLine("The node has no element parent.");
        }

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
