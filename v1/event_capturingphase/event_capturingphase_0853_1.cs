using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class CapturingDemo
{
    // Simple listener that prints the phase it is called in
    class MyListener : IEventListener
    {
        public void HandleEvent(Event @event)
        {
            // The event is being processed in the capturing phase
            if (@event.EventPhase == Event.CapturingPhase)
                Console.WriteLine("Capturing listener invoked for target: " + @event.Target);
        }
    }

    static void Main()
    {
        // Load a tiny SVG document (could be any valid SVG)
        var doc = new SVGDocument("<svg xmlns='http://www.w3.org/2000/svg'><rect id='r' width='100' height='100'/></svg>");

        // Get the rectangle element that will be the event target
        IEventTarget rect = (IEventTarget)doc.GetElementById("r");

        // Register a listener on the rectangle **with capture = true**
        rect.AddEventListener("click", new MyListener(), useCapture: true);

        // Create a click event and dispatch it to the rectangle
        Event click = new Event("click");
        rect.DispatchEvent(click);
    }
}
