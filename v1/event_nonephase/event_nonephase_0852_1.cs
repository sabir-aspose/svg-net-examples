using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document
        var svgDoc = new SVGDocument();
        var rect = svgDoc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "steelblue");
        svgDoc.RootElement.AppendChild(rect);

        // 2. Register a listener on the rectangle
        rect.AddEventListener("click", new DOMEventHandler(OnRectClick), false);

        // 3. Create a UIEvent (base class for MouseEvent, KeyboardEvent, …)
        var clickEvent = svgDoc.CreateEvent("UIEvent") as UIEvent;
        clickEvent.InitEvent("click", true, true);   // type, bubbles, cancelable

        // 4. Explicitly set the phase to NonePhase before dispatch
        clickEvent.EventPhase = Event.NonePhase;

        // 5. Dispatch the event – the listener will see the phase as NonePhase
        rect.DispatchEvent(clickEvent);
    }

    // Listener that prints the current phase
    private static void OnRectClick(Event ev)
    {
        Console.WriteLine($"Event type: {ev.Type}");
        Console.WriteLine($"Phase: {ev.EventPhase}"); // will output the numeric value of Event.NonePhase
    }
}
