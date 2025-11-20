using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class MyListener : IEventListener
{
    public void HandleEvent(Event @event)
    {
        // Show the two EventTarget properties
        Console.WriteLine($"Event type      : {@event.Type}");
        Console.WriteLine($"Target          : {@event.Target}");
        Console.WriteLine($"CurrentTarget   : {@event.CurrentTarget}");
    }
}

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. The root <svg> element implements IEventTarget
        IEventTarget root = svgDoc.RootElement as IEventTarget;

        // 3. Register a listener for a custom event named "myclick"
        root.AddEventListener("myclick", new MyListener());

        // 4. Create the event (type, bubbles, cancelable)
        var ev = new Event("myclick", bubbles: true, cancelable: true);

        // 5. Dispatch the event – listeners on the root will be invoked
        bool notCancelled = root.DispatchEvent(ev);

        Console.WriteLine($"Event was {(notCancelled ? "not" : "already")} cancelled.");
    }
}
