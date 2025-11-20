using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class ClickListener : IEventListener
{
    // Called automatically when the registered event occurs
    public void HandleEvent(Event @event)
    {
        Console.WriteLine("SVG element was clicked!");
        // Prevent default action if you wish:
        // @event.PreventDefault();
    }
}

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // Cast the node to IEventTarget (all nodes implement it)
        IEventTarget target = (IEventTarget)rect;

        // Register a listener for the "click" event
        target.AddEventListener("click", new ClickListener());

        // Create a synthetic click event via the document’s IDocumentEvent
        var docEvent = (IDocumentEvent)doc;               // IDocumentEvent is implemented by the document
        Event click = docEvent.CreateEvent("MouseEvent"); // type supported by the implementation

        // Dispatch the event – the listener above will be invoked
        bool notCancelled = target.DispatchEvent(click);
        Console.WriteLine($"Event cancelled? {!notCancelled}");
    }
}
