using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element implements IGlobalEventHandlers
        var root = doc.RootElement;

        // Subscribe to the mouse‑over event
        root.OnMouseOver += OnMouseOver;

        // Render or otherwise keep the document alive so the event can fire.
        // (In a real UI you would display the SVG; here we just keep the process alive.)
        Console.WriteLine("Hover over elements in the SVG – press Enter to exit.");
        Console.ReadLine();
    }

    // Event handler for mouse‑over
    private static void OnMouseOver(object sender, DOMEventArgs e)
    {
        // Cast the generic DOMEventArgs to MouseEvent to get mouse‑specific data
        if (e is MouseEvent mouseEvt)
        {
            // The element the pointer is coming from (or null if none)
            EventTarget related = mouseEvt.RelatedTarget;

            // Show the information
            Console.WriteLine($"MouseOver on '{((Element)sender).Id}'. " +
                              $"Related target: {(related != null ? ((Element)related).Id : "null")}");
        }
    }
}
