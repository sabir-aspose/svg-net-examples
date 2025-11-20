using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class ClickListener : IEventListener
{
    // This method is invoked whenever the registered event fires.
    public void HandleEvent(Event @event)
    {
        Console.WriteLine("SVG element was clicked!");
        // Prevent the default action if required:
        // @event.PreventDefault();
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new SvgDocument("sample.svg");

        // Get the root <svg> element – it implements IEventTarget
        var root = doc.RootElement;   // type: SvgSvgElement, inherits IEventTarget

        // Create the listener instance
        var listener = new ClickListener();

        // Register the listener for the "click" event
        root.AddEventListener("click", listener);

        // (Optional) Dispatch a synthetic click to see the handler run
        var clickEvent = new Event("click", true, true);
        root.DispatchEvent(clickEvent);
    }
}
