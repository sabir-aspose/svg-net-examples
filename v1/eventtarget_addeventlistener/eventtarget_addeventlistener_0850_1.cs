using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // 1️⃣  Listener that implements IEventListener
    class ClickListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            // The event object gives you access to target, type, etc.
            Console.WriteLine($"Clicked element: {@event.Target.NodeName}");
        }
    }

    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SvgDocument("sample.svg");

        // Grab an element we want to listen to – e.g. a rectangle with id="box"
        var rect = doc.GetElementById("box") as SvgElement;
        if (rect == null) return;

        // 2️⃣  Register the listener for the "click" event (bubbling phase)
        rect.AddEventListener("click", new ClickListener(), useCapture: false);

        // Simulate a click – in a real scenario the SVG would be rendered
        // and the user would click with a mouse. Here we fire the event manually:
        var clickEvent = new Event("click", rect);
        rect.DispatchEvent(clickEvent);   // DispatchEvent is part of the DOM API

        // Output: Clicked element: rect
    }
}
