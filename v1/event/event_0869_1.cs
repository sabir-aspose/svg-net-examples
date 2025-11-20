using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class ClickListener : IEventListener
{
    // Called automatically when the event is raised
    public void HandleEvent(Event evt)
    {
        // Cancel the default action (if any) and write a message
        evt.PreventDefault();
        Console.WriteLine("Rectangle was clicked – default action prevented.");
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // Get the element we want to listen to (e.g., a <rect id="myRect"/>)
        var rect = doc.GetElementById("myRect") as SVGElement;

        // Register the listener for the "click" event
        rect.AddEventListener("click", new ClickListener(), useCapture: false);

        // -----------------------------------------------------------------
        // At this point the listener is ready. When the SVG is rendered
        // inside an Aspose.SVG viewer or exported, clicking the rectangle
        // will invoke ClickListener.HandleEvent, where we call
        // PreventDefault() to stop any default handling.
        // -----------------------------------------------------------------
    }
}
