using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // Simple listener that writes the event type and cancels it
    class MyListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            Console.WriteLine($"Event received: {@event.Type}");
            // Cancel the default action if the event is cancelable
            if (@event.Cancelable) @event.PreventDefault();
        }
    }

    static void Main()
    {
        // Load a tiny SVG document (or create a new one)
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        doc.RootElement.AppendChild(rect);

        // Register the listener for a custom UI event named "myui"
        rect.AddEventListener("myui", new MyListener(), useCapture: false);

        // Create the UIEvent (type = "myui")
        var uiEvent = new UIEvent("myui",
            new Dictionary<string, object>
            {
                { "bubbles", true },
                { "cancelable", true }
            });

        // Initialise the event (alternative to the dictionary above)
        uiEvent.InitEvent("myui", bubbles: true, cancelable: true);

        // Dispatch the event – the listener will be invoked
        bool defaultNotPrevented = rect.DispatchEvent(uiEvent);
        Console.WriteLine($"Default action performed: {defaultNotPrevented}");
    }
}
