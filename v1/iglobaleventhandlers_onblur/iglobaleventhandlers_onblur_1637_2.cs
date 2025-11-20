using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;                     // <svg> element

        // Create a rectangle that can receive focus
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "lightblue");
        rect.SetAttribute("tabindex", "0"); // makes the element focusable

        // Attach a handler for the blur event
        // All SVG elements implement IGlobalEventHandlers, so we can cast safely
        ((IGlobalEventHandlers)rect).OnBlur += Rect_OnBlur;

        // Add the rectangle to the SVG tree
        root.AppendChild(rect);

        // (Optional) Save the SVG so you can open it in a browser and test the blur
        doc.Save("blur_example.svg");
    }

    // This method matches the DOMEventHandler delegate signature
    private static void Rect_OnBlur(object sender, DOMEvent e)
    {
        Console.WriteLine("Rectangle lost focus – blur event fired.");
    }
}
