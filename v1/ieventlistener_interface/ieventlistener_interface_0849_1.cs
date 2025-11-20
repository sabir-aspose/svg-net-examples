using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class ClickListener : IEventListener
{
    // Called automatically when a "click" event reaches the target.
    public void HandleEvent(Event @event)
    {
        Console.WriteLine("SVG element was clicked.");
        // You can inspect @event, stop propagation, etc.
    }
}

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document.
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 2. Cast the element to IEventTarget (all nodes implement it).
        IEventTarget target = (IEventTarget)rect;

        // 3. Register our listener for the "click" event.
        target.AddEventListener("click", new ClickListener());

        // 4. (Optional) Save the SVG – the listener works at runtime when the SVG
        //    is rendered in a viewer that supports DOM events.
        doc.Save("example.svg");
    }
}
