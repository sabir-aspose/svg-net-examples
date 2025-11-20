using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create one)
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect") as SVGRectElement;

        // Set some visual attributes so the rectangle is visible
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");

        // Add the rectangle to the SVG root
        doc.RootElement.AppendChild(rect);

        // Subscribe to the OnMouseOver event (IGlobalEventHandlers)
        // All SVG elements implement IGlobalEventHandlers, so we can cast safely.
        ((IGlobalEventHandlers)rect).OnMouseOver += Rect_OnMouseOver;

        // Save the SVG – the event will be active when the file is opened
        // in an interactive viewer that supports Aspose.SVG event handling.
        doc.Save("mouseover_example.svg");
    }

    // Event handler that will be called when the mouse enters the rectangle
    private static void Rect_OnMouseOver(object sender, DOMEvent e)
    {
        Console.WriteLine("Mouse entered the rectangle!");
        // You can inspect e.Target, e.ClientX, e.ClientY, etc.
    }
}
