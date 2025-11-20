using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG will do)
        var svgDoc = new SVGDocument();
        svgDoc.LoadSvg(@"sample.svg");               // <-- your SVG file

        // 2. Find a target element – here we pick the first <rect>
        var rect = svgDoc.RootElement.GetElementsByTagName("rect")[0];

        // 3. Register a click listener on the rectangle
        rect.AddEventListener("click", (Event ev) =>
        {
            // The event is a MouseEvent – cast it to access mouse‑specific data
            var mouseEv = ev as MouseEvent;
            if (mouseEv != null)
            {
                // 4. Read the vertical coordinate relative to the viewport
                long yInViewport = mouseEv.ClientY;
                Console.WriteLine($"Click occurred at viewport Y = {yInViewport}");
            }
        });

        // 5. (Optional) Simulate a click at a known position – useful for testing
        var init = new System.Collections.Generic.Dictionary<string, object>
        {
            { "clientX", 120L },   // horizontal coordinate (optional)
            { "clientY", 85L }     // vertical coordinate we want to test
        };
        var simulatedClick = new MouseEvent("click", init);
        rect.DispatchEvent(simulatedClick);
    }
}
