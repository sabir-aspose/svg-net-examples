using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create a tiny SVG document with a single rectangle.
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("id", "myRect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 2. Attach a listener that will read the TimeStamp when the event fires.
        rect.AddEventListener("click", new ClickListener(), useCapture: false);

        // 3. Simulate a click by creating a TimeEvent and dispatching it.
        //    (In a real UI the browser would generate the event automatically.)
        var clickEvent = new TimeEvent();
        clickEvent.InitTimeEvent("click", viewArg: null, detailArg: 0);
        rect.DispatchEvent(clickEvent);
    }

    // Listener implementation – the only method required by IEventListener.
    private class ClickListener : IEventListener
    {
        public void HandleEvent(Event ev)
        {
            // ev.TimeStamp is the creation time of the event (ms since epoch).
            ulong ts = ev.TimeStamp;

            // 0 means the platform could not supply a timestamp.
            if (ts == 0)
                Console.WriteLine($"Event '{ev.Type}' has no timestamp (value = 0).");
            else
                Console.WriteLine($"Event '{ev.Type}' timestamp = {ts} ms since epoch.");
        }
    }
}
