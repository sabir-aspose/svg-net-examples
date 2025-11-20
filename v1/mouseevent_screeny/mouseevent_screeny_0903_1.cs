using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (or any element you want to monitor)
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // Attach a mouse‑click handler
        rect.AddEventListener("click", new Action<Event>(OnClick));

        // Render or otherwise keep the document alive so the event can fire
        // (In a real UI you would display the SVG in a viewer; here we just keep the process alive)
        Console.WriteLine("Click on the rectangle in the viewer to see ScreenY.");
        Console.ReadLine();
    }

    // Event handler receives a generic Event – cast it to MouseEvent to access ScreenY
    private static void OnClick(Event ev)
    {
        if (ev is MouseEvent mouseEv)
        {
            long screenY = mouseEv.ScreenY;   // vertical screen coordinate
            Console.WriteLine($"Mouse click screen Y = {screenY}");
        }
    }
}
