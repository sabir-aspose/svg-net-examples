using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (any valid SVG file)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Get the root <svg> element
        Element root = doc.RootElement;

        // Assume the SVG has a <rect id="oldRect"> we want to replace
        Element oldRect = (Element)root.GetElementById("oldRect");

        // Create a new <circle> element that will replace the <rect>
        Element newCircle = doc.CreateElement("circle");
        newCircle.SetAttribute("cx", "50");
        newCircle.SetAttribute("cy", "50");
        newCircle.SetAttribute("r",  "30");
        newCircle.SetAttribute("fill", "red");

        // Replace the old rectangle with the new circle
        Node removed = root.ReplaceChild(newCircle, oldRect);

        Console.WriteLine($"Replaced node id='{removed.GetAttribute("id")}' with a circle.");

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
