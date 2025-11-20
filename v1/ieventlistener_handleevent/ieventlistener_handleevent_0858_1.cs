using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class ClickListener : IEventListener
{
    // This method is invoked whenever the registered event fires.
    public void HandleEvent(Event @event)
    {
        Console.WriteLine($"Clicked on element <{@event.Target.NodeName}>");

        // Prevent the default SVG action (if any) and stop further bubbling.
        @event.PreventDefault();
        @event.StopPropagation();
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document.
        var doc = new SVGDocument("sample.svg");

        // Get the element we want to listen to – e.g., the first <rect>.
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as Element;

        // Create the listener and register it for the "click" event.
        var listener = new ClickListener();
        rect.AddEventListener("click", listener, false);

        // (In a real scenario the document would be rendered or interacted with.
        //  Here we just demonstrate registration; the listener will fire when
        //  the SVG is displayed in a viewer that supports events.)

        // When finished, remove the listener.
        rect.RemoveEventListener("click", listener, false);
    }
}
