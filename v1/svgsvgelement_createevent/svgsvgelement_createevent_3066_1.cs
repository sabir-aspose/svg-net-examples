using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var doc = new Document("<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'></svg>");

        // The root <svg> element – it implements IEventTarget
        SVGSVGElement root = (SVGSVGElement)doc.RootElement;

        // 1️⃣ Create a "click" event on the SVG element
        Event clickEvent = root.CreateEvent("click");

        // 2️⃣ Initialise the event (bubbles = true, cancelable = true)
        clickEvent.InitEvent("click", true, true);

        // 3️⃣ Register a listener that will be called when the event is dispatched
        root.AddEventListener("click", new SimpleListener());

        // 4️⃣ Dispatch the event (DispatchEvent is part of the DOM API – available in Aspose.SVG)
        root.DispatchEvent(clickEvent);
    }
}

// Simple listener that writes to the console when the event fires
class SimpleListener : IEventListener
{
    public void HandleEvent(Event ev)
    {
        Console.WriteLine($"Event '{ev.Type}' received on <svg> element.");
    }
}
