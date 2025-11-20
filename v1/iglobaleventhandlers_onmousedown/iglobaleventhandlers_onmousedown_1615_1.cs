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

        // Set some visual attributes so the rectangle is visible
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "orange");

        // Add the rectangle to the SVG root
        doc.RootElement.AppendChild(rect);

        // -------------------------------------------------
        // Subscribe to the mouse‑down event of the rectangle
        // -------------------------------------------------
        // All SVG elements implement IGlobalEventHandlers, so we can cast
        // to the interface and attach a handler.
        ((IGlobalEventHandlers)rect).OnMouseDown += Rect_OnMouseDown;

        // Render the SVG to a bitmap (the rendering surface will fire the event
        // when the user clicks on the rectangle).  Here we just save the SVG
        // to demonstrate that the document is valid.
        doc.Save("output.svg");
        Console.WriteLine("SVG saved. Click the rectangle in a viewer that supports Aspose.SVG events to see the handler run.");
    }

    // Event handler – will be called when the rectangle receives a mouse‑down.
    private static void Rect_OnMouseDown(object sender, DOMEvent e)
    {
        Console.WriteLine("Rectangle was clicked!  Event type: " + e.Type);
    }
}
