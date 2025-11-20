using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (it derives from EventTarget)
        var doc = new Document();

        // 2. Subscribe to a built‑in DOM event (OnEnded)
        doc.OnEnded += (sender, args) =>
        {
            Console.WriteLine("Document.OnEnded event fired.");
        };

        // 3. Create a custom event instance
        Event custom = doc.CreateEvent("CustomEvent");   // event type string
        custom.InitEvent("CustomEvent", bubbles: true, cancelable: false);

        // 4. Dispatch the custom event – it will travel the DOM tree
        bool dispatched = doc.DispatchEvent(custom);
        Console.WriteLine($"Custom event dispatched: {dispatched}");
    }
}
