using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Load or create an SVG document (here we just create an empty one)
        var svgDoc = new SVGDocument();

        // 2. Obtain the IDocumentEvent interface from the document
        IDocumentEvent docEvent = (IDocumentEvent)svgDoc;

        // 3. Create a CustomEvent instance via CreateEvent
        Event ev = docEvent.CreateEvent("CustomEvent");
        var custom = (CustomEvent)ev;               // safe cast – we know the type

        // 4. Initialise the event – type, bubbles, cancelable, custom data
        var detail = new Dictionary<string, object>
        {
            { "message", "Hello from CustomEvent" },
            { "value", 42 }
        };
        custom.InitCustomEvent(
            type: "myCustom",      // event name
            bubbles: true,         // can bubble through the DOM tree
            cancelable: false,     // cannot be cancelled
            detail: detail);       // your own payload

        // 5. Inspect the event properties (normally you would dispatch it)
        Console.WriteLine($"Type: {custom.Type}");
        Console.WriteLine($"Bubbles: {custom.Bubbles}");
        Console.WriteLine($"Cancelable: {custom.Cancelable}");

        // 6. Access the custom data (detail) – it is stored in the InitCustomEvent argument
        var payload = (IDictionary<string, object>)detail;
        Console.WriteLine($"Detail – message: {payload["message"]}, value: {payload["value"]}");
    }
}
