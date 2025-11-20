using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    // Listener that stops further processing of the event
    class StopperListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            Console.WriteLine("StopperListener invoked – stopping propagation.");
            @event.StopImmediatePropagation();   // <-- the API we are demonstrating
        }
    }

    // A second listener that would run if propagation were not stopped
    class SecondListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            Console.WriteLine("SecondListener invoked – you should NOT see this line.");
        }
    }

    static void Main()
    {
        // Load a simple SVG document (any SVG will do)
        var doc = new SVGDocument();
        var circle = doc.CreateElementNS(SVGNamespace.SVG, "circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        circle.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(circle);

        // Register two click listeners on the same element
        circle.AddEventListener("click", new StopperListener(), false);
        circle.AddEventListener("click", new SecondListener(), false);

        // Simulate a click event – in real code the user would click the SVG
        var click = doc.CreateEvent("MouseEvent") as UIEvent;
        click.InitEvent("click", true, true);
        circle.DispatchEvent(click);

        // Output:
        // StopperListener invoked – stopping propagation.
        // (SecondListener is never called)
    }
}
