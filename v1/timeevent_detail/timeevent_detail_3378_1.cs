using System;
using Aspose.Svg;
using Aspose.Svg.Events;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a simple animation.
        var doc = new SVGDocument("animation.svg");

        // Create a TimeEvent instance via the document’s event factory.
        // (The factory method is part of the DocumentEvent interface – it
        // returns a generic Event that we can cast to TimeEvent.)
        var genericEvent = doc.CreateEvent("TimeEvent");
        var timeEvent = (TimeEvent)genericEvent;

        // Initialise the event: type = "repeatEvent",
        // view = null (no specific view needed), detail = 0 (will be
        // overwritten by the dispatcher when the animation repeats).
        timeEvent.InitTimeEvent("repeatEvent", null, 0);

        // Attach a listener that will be called each time the animation repeats.
        doc.RootElement.AddEventListener("repeatEvent", (e) =>
        {
            var ev = (TimeEvent)e;
            Console.WriteLine($"Animation repeated – repeat number = {ev.Detail}");
        }, useCapture: false);

        // Render the document (or otherwise trigger the animation).  The
        // dispatcher will fire the repeatEvent and the listener will print
        // the repeat number stored in Detail.
        doc.RenderToFile("output.png");
    }
}
