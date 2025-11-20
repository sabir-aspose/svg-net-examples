using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (replace with your own path)
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Get the first <rect> element – any SVGElement works the same way
        var rect = (SVGRectElement)svgDoc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Register a click‑event listener on the rectangle
        rect.AddEventListener("click", new Action<MouseEvent>(OnRectClicked));

        // (Optional) Save the document again – the listener is kept in memory only
        // svgDoc.Save("sample_with_listener.svg");
    }

    // 4. Event handler – receives the MouseEvent instance
    private static void OnRectClicked(MouseEvent e)
    {
        // ClientX / ClientY are coordinates relative to the SVG viewport
        long x = e.ClientX;
        long y = e.ClientY;

        Console.WriteLine($"Rectangle clicked at viewport coordinates: ({x}, {y})");
    }
}
