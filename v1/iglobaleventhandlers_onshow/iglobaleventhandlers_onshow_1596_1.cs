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

        // The <svg> element implements IGlobalEventHandlers,
        // so we can subscribe to its OnShow event.
        ((IGlobalEventHandlers)root).OnShow += Root_OnShow;

        // Simulate a “show” – in a real scenario the renderer would fire it.
        // Here we raise it manually for demonstration purposes.
        ((IGlobalEventHandlers)root).OnShow?.Invoke(root, new DOMEvent("show"));

        // Save the document (optional)
        doc.Save("output.svg");
    }

    // Event handler that will be called when the element is shown
    private static void Root_OnShow(object sender, DOMEvent e)
    {
        Console.WriteLine("The SVG root element has been shown.");
        // You can place any custom logic here (e.g., logging, animation start, etc.)
    }
}
