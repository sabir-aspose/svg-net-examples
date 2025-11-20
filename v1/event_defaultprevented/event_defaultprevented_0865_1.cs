using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class CancelListener : IEventListener
{
    public void HandleEvent(Event @event)
    {
        // Cancel the default action of a cancelable event
        @event.PreventDefault();

        // Show that the event is now marked as cancelled
        Console.WriteLine($"Inside listener – DefaultPrevented = {@event.DefaultPrevented}");
    }
}

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document with a rectangle
        var doc   = new SVGDocument();
        var rect  = doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "green");
        doc.RootElement.AppendChild(rect);

        // 2. Register a listener for the "click" event
        rect.AddEventListener("click", new CancelListener(), useCapture: false);

        // 3. Create a cancelable UIEvent (MouseEvent is a UIEvent)
        var click = doc.CreateEvent("MouseEvent") as UIEvent;
        click?.InitEvent("click", bubbles: true, cancelable: true);   // type, bubbles, cancelable

        // 4. Dispatch the event – the listener will call PreventDefault()
        rect.DispatchEvent(click);

        // 5. After dispatch the property tells us whether the default was prevented
        Console.WriteLine($"After dispatch – DefaultPrevented = {click.DefaultPrevented}");
    }
}
