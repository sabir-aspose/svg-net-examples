using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new Document("sample.svg");

        // Subscribe to the document‑level focus event
        doc.OnFocus += (sender, args) =>
        {
            // The event object is a FocusEvent
            var focusEvt = (FocusEvent)args.Event;

            Console.WriteLine($"Focus event type: {focusEvt.Type}");
            Console.WriteLine($"Bubbles: {focusEvt.Bubbles}");
            Console.WriteLine($"Cancelable: {focusEvt.Cancelable}");

            // Show the element that previously had focus (if any)
            if (focusEvt.RelatedTarget != null)
                Console.WriteLine($"Related target id: {focusEvt.RelatedTarget.Id}");
        };

        // Programmatically create and dispatch a FocusEvent on the root element
        var root = doc.DocumentElement;                         // IEventTarget
        var init = new Dictionary<string, object>
        {
            { "bubbles", true },
            { "cancelable", true }
        };
        var ev = new FocusEvent("focus", init);
        root.DispatchEvent(ev);   // fires the handler above
    }
}
