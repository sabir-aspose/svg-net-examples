using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class ClickListener : IEventListener
{
    // This method is invoked when the registered event occurs.
    public void HandleEvent(Event @event)
    {
        Console.WriteLine("Rectangle clicked – stopping propagation.");
        // Prevent the click from reaching parent elements.
        @event.StopPropagation();
    }
}

class Program
{
    static void Main()
    {
        // Load a simple SVG document.
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "40");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // Register the listener for the "click" event on the rectangle.
        rect.AddEventListener("click", new ClickListener(), false);

        // Simulate a click event on the rectangle.
        var click = doc.CreateEvent("MouseEvent") as UIEvent;
        click?.InitEvent("click", true, true);   // (type, bubbles, cancelable)
        rect.DispatchEvent(click);

        // If there were a parent element with its own click listener,
        // it would NOT be invoked because we called StopPropagation().
    }
}
