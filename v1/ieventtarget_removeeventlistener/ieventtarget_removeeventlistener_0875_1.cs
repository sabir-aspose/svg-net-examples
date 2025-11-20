using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class ClickListener : IEventListener
{
    public void HandleEvent(Event ev)
    {
        Console.WriteLine("Rectangle was clicked.");
    }
}

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document with a rectangle.
        var doc = new SVGDocument();
        var rect = doc.CreateElementNS(SVGDOMImplementation.SVG_NAMESPACE_URI, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 2. Create a listener instance.
        var listener = new ClickListener();

        // (Normally you would attach it with AddEventListener, but the
        //  focus here is on removal, which is fully covered by the context.)

        // 3. Remove the listener from the rectangle.
        //    The rectangle implements IEventTarget, so we cast to it.
        ((IEventTarget)rect).RemoveEventListener("click", listener, false);

        // 4. Save the SVG (optional – just to show the document is still valid).
        doc.Save("output.svg");
    }
}
