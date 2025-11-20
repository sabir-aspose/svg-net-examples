using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class AtTargetDemo
{
    // Simple listener that prints the phase of the received event
    class MyListener : IEventListener
    {
        public void HandleEvent(Event ev)
        {
            // The Event class does not expose a named property for the phase,
            // but the constant can be used in a comparison if such a property exists.
            // Here we just show the constant usage.
            Console.WriteLine($"Event type: {ev.Type}");
            Console.WriteLine($"Target element id: {ev.Target?.Id}");
            Console.WriteLine($"Phase constant value: {Event.AtTargetPhase}");
        }
    }

    static void Main()
    {
        // 1. Load a tiny SVG document (or create one)
        var svgDoc = new SVGDocument();
        var root   = svgDoc.RootElement;

        // 2. Add a rectangle that we will click
        var rect = svgDoc.CreateElement("rect");
        rect.SetAttribute("id", "myRect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        root.AppendChild(rect);

        // 3. Register the listener for a custom event (e.g., "click")
        var listener = new MyListener();
        ((IEventTarget)rect).AddEventListener("click", listener, useCapture: false);

        // 4. Create and initialise the event
        var clickEvent = new Event();
        clickEvent.InitEvent("click", bubbles: true, cancelable: true);

        // 5. Dispatch the event – the listener will be invoked
        ((IEventTarget)rect).DispatchEvent(clickEvent);
    }
}
