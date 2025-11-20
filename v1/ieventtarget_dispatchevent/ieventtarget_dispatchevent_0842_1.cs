using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create a tiny SVG document with a single <rect> element.
        var doc   = new SVGDocument();
        var rect  = (SVGElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width",  "80");
        rect.SetAttribute("height", "40");
        doc.RootElement.AppendChild(rect);

        // 2. Build a custom event (type = "myclick").
        //    The event is created through the document and then initialized.
        var ev = (Event)doc.CreateEvent("Event");
        ev.InitEvent("myclick", /*canBubble*/ true, /*cancelable*/ true);

        // 3. Dispatch the event on the <rect> element.
        //    The element implements IEventTarget, so we cast it.
        bool defaultNotPrevented = ((IEventTarget)rect).DispatchEvent(ev);

        // 4. Show the result.
        Console.WriteLine($"Event was dispatched. Default prevented? {!defaultNotPrevented}");
        // 5. (Optional) read the original target from the event object.
        Console.WriteLine($"Event.Target is the same element: {ev.Target == rect}");
    }
}
