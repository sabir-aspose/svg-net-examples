using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Events;   // IEventListener, Event
using Aspose.Svg.Dom;          // SVGDocument, Element

// A simple listener that implements IEventListener
class ClickListener : IEventListener
{
    public void HandleEvent(Event ev)
    {
        Console.WriteLine("SVG element was clicked.");
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element is an EventTarget
        Element root = doc.RootElement;   // inherits from EventTarget

        // Create a listener instance (assume it was added earlier)
        var listener = new ClickListener();

        // -------------------------------------------------
        // Detach the listener so it will never be invoked again
        // (remove from the bubbling phase – useCapture = false)
        root.RemoveEventListener("click", listener, false);
        // -------------------------------------------------

        // Continue working with the document, e.g. save it
        doc.Save("output.svg");
    }
}
