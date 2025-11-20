using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create one)
        var doc = new SVGDocument();
        var root = doc.RootElement;               // <svg> element

        // 1️⃣ Create a custom event of type "my:event"
        var initData = new Dictionary<string, object>
        {
            { "message", "Hello from CustomEvent!" },
            { "value", 42 }
        };
        var custom = new CustomEvent("my:event", initData);

        // 2️⃣ Initialise the event (bubbles = true, cancelable = false, payload = initData)
        custom.InitCustomEvent("my:event", true, false, initData);

        // 3️⃣ Attach a listener that reads the payload
        root.AddEventListener("my:event", new MyListener());

        // 4️⃣ Dispatch the event
        root.DispatchEvent(custom);
    }
}

// Simple listener that prints the custom data
class MyListener : IEventListener
{
    public void HandleEvent(Event @event)
    {
        var ce = @event as CustomEvent;
        if (ce?.Detail is IDictionary<string, object> data)
        {
            Console.WriteLine(data["message"]);   // → Hello from CustomEvent!
            Console.WriteLine(data["value"]);     // → 42
        }
    }
}
