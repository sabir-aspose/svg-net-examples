using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // Simple listener that prints some UIEvent data
    class MyListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            var ui = @event as UIEvent;
            Console.WriteLine($"UIEvent type: {@event.Type}");
            Console.WriteLine($"ScreenX/Y: {ui?.ScreenX}, {ui?.ScreenY}");
            Console.WriteLine($"ShiftKey: {ui?.ShiftKey}");
        }
    }

    static void Main()
    {
        // Load or create an SVG document
        var doc = new SVGDocument();
        var root = doc.RootElement;                     // IEventTarget

        // Register the listener for a custom event named "myui"
        root.AddEventListener("myui", new MyListener(), false);

        // Create a UIEvent instance
        var init = new Dictionary<string, object>
        {
            { "bubbles", true },
            { "cancelable", true }
        };
        var uiEvent = new UIEvent("myui", init);
        uiEvent.InitEvent("myui", true, true);          // set bubbles & cancelable

        // Dispatch the event – listeners will be invoked
        bool defaultPrevented = !root.DispatchEvent(uiEvent);
        Console.WriteLine($"Default prevented? {!defaultPrevented}");
    }
}
