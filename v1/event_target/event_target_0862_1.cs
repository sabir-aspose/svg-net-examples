using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a <rect id="box">
        var doc = new SVGDocument("sample.svg");

        // Get the rectangle element – we will attach the listener to the root <svg>
        var root = doc.RootElement;               // IEventTarget (the <svg> element)

        // Add a click listener to the root element
        root.AddEventListener("click", OnSvgClick, false);

        // Simulate a click on the rectangle (normally this would be a real UI click)
        var rect = doc.GetElementById("box");
        var clickEvent = new Event("click");
        rect.DispatchEvent(clickEvent);   // the event originates from the rectangle

        // Clean‑up
        doc.Dispose();
    }

    // Listener that receives the event object
    private static void OnSvgClick(DOMEventHandlerArgs args)
    {
        // The event that triggered this handler
        Event ev = args.Event;

        // The element that was the original target of the event
        EventTarget originalTarget = ev.Target;

        // Cast to Element to read its attributes (e.g., id)
        if (originalTarget is Element elem)
        {
            Console.WriteLine($"Clicked element id: {elem.GetAttribute("id")}");
        }
        else
        {
            Console.WriteLine("Clicked target is not an Element.");
        }
    }
}
