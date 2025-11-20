using System;
using Aspose.Svg;
using Aspose.Svg.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains an animation
        var svgDoc = new SVGDocument("animation.svg");

        // Register a listener for a time‑based event (e.g., "beginEvent")
        svgDoc.AddEventListener("beginEvent", (IEvent ev) =>
        {
            // The event is a TimeEvent – cast it safely
            if (ev is TimeEvent timeEv)
            {
                // Retrieve the view that generated the event
                IAbstractView view = timeEv.View;

                // For demonstration, just print the type name
                Console.WriteLine($"TimeEvent View type: {view?.GetType().Name ?? "null"}");
            }
        });

        // Force the SVG to be rendered so that the animation runs
        // (the rendering process will dispatch the time events)
        var renderer = new Aspose.Svg.Rendering.SvgRenderer();
        renderer.Render(svgDoc, "output.png");
    }
}
