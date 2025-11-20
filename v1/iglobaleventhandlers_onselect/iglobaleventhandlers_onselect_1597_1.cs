using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // Create a rectangle that will receive the OnSelect event
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "lightblue");

        // Attach a handler to the OnSelect event (IGlobalEventHandlers)
        rect.OnSelect += (sender, args) =>
        {
            Console.WriteLine("Rectangle was selected!");
        };

        // Add the rectangle to the SVG tree
        root.AppendChild(rect);

        // (Optional) Save the SVG – the file can be opened in a browser
        doc.Save("example.svg");
        Console.WriteLine("SVG saved. Select the rectangle in a supporting viewer to see the event.");
    }
}
