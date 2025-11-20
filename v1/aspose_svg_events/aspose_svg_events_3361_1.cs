using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new Document("input.svg");

        // 2. Get the root <svg> element – it implements IEventTarget.
        var svgRoot = (SVGSVGElement)doc.RootElement;

        // 3. Create a custom event (type name can be any string you like).
        Event customEvent = doc.CreateEvent("CustomEvent");

        // 4. Initialise the event: type, bubbles, cancelable.
        customEvent.InitEvent("myCustom", bubbles: true, cancelable: true);

        // 5. Dispatch the event on the <svg> element.
        bool dispatched = svgRoot.DispatchEvent(customEvent);

        Console.WriteLine($"Custom event dispatched: {dispatched}");
    }
}
