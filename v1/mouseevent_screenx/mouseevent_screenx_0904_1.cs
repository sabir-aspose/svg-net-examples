using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG (any valid SVG will do – here we create a tiny one in‑memory)
        var svgDoc = new SVGDocument();
        var root = svgDoc.RootElement;               // <svg> element

        // Attach a click event handler
        root.AddEventListener("click", new EventListener((evt) =>
        {
            // Cast the generic IEvent to MouseEvent to access mouse‑specific data
            if (evt is MouseEvent mouseEvt)
            {
                long screenX = mouseEvt.ScreenX;     // ← the property we are interested in
                Console.WriteLine($"Click at screen X = {screenX}");
            }
        }), useCapture: false);

        // Simulate a click event at a given screen position (for demo purposes)
        var init = new System.Collections.Generic.Dictionary<string, object>
        {
            { "screenX", 350L },   // fake screen X coordinate
            { "screenY", 200L }    // fake screen Y coordinate (not used here)
        };
        var clickEvent = new MouseEvent("click", init);
        root.DispatchEvent(clickEvent);
    }
}
