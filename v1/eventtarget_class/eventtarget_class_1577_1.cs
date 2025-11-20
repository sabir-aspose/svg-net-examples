using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class ClickListener : IEventListener
{
    public void HandleEvent(Event @event)
    {
        // The node that originally received the event
        EventTarget original = @event.Target;
        // The node whose listeners are currently executing
        EventTarget current  = @event.CurrentTarget;

        Console.WriteLine($"Event received. Target tag: {original.GetType().Name}, " +
                          $"CurrentTarget tag: {current.GetType().Name}");
    }
}

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create one)
        var doc = new SVGDocument();
        var root = doc.RootElement;                     // <svg> element
        var target = (EventTarget)root;                 // cast to EventTarget

        // Register a listener for a custom "click" event
        target.AddEventListener("click", new ClickListener());

        // Create and dispatch the event
        var clickEvent = new Event("click");            // bubbling = false, cancelable = false by default
        target.DispatchEvent(clickEvent);
    }
}
