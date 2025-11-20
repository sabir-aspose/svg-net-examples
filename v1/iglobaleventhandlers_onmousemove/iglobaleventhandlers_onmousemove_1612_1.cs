using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element – it implements IGlobalEventHandlers
        var rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Subscribe to the OnMouseMove event
        rect.OnMouseMove += Rect_OnMouseMove;

        // Normally the SVG would be displayed in a viewer that raises the event.
        // For this demo we just keep the program alive.
        Console.WriteLine("Move the mouse over the rectangle in the viewer to see the handler fire.");
        Console.ReadLine();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Rect_OnMouseMove(object sender, DOMEvent e)
    {
        // e.ClientX / e.ClientY give the mouse position relative to the viewport
        Console.WriteLine($"Mouse moved – X:{e.ClientX}, Y:{e.ClientY}");
    }
}
