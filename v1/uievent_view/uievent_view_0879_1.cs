using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (or create an empty one)
        var doc = new SVGDocument();
        var root = doc.RootElement;               // IEventTarget

        // 2. Create a UIEvent – here a generic "click" event
        var init = new Dictionary<string, object>
        {
            // optional initialisation dictionary (bubbles, cancelable, etc.)
            { "bubbles", true },
            { "cancelable", true }
        };
        UIEvent clickEvent = new UIEvent("click", init);

        // 3. Dispatch the event on the SVG root element
        bool notCancelled = root.DispatchEvent(clickEvent);

        // 4. After dispatch you can read the View property.
        //    Because we created the event manually, View is still null.
        IWindow sourceWindow = clickEvent.View;

        Console.WriteLine($"Event was cancelled? {!notCancelled}");
        Console.WriteLine($"View (window that generated the event) is null? {sourceWindow == null}");
    }
}
