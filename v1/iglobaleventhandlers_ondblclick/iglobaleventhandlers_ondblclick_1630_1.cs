using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect") as SVGRectElement;

        // Set some basic attributes so the rectangle is visible
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "40");
        rect.SetAttribute("fill", "lightblue");

        // Attach a double‑click handler
        rect.OnDblClick += (sender, args) =>
        {
            Console.WriteLine("Rectangle was double‑clicked!");
            // Example of changing an attribute in response
            rect.SetAttribute("fill", "orange");
        };

        // Add the rectangle to the SVG root and save the file
        doc.RootElement.AppendChild(rect);
        doc.Save("output.svg");
    }
}
