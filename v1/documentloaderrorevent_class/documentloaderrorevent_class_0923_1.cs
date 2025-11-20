using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG that references a non‑existent external image.
        var doc = new SVGDocument();
        doc.Load("sample-with-missing-image.svg");

        // Register a listener for the DocumentLoadErrorEvent.
        doc.AddEventListener("loaderror", new LoadErrorListener());

        // Force the document to resolve external resources.
        // (In a real scenario this happens automatically during rendering.)
        doc.Render(new SvgRenderer());   // rendering will trigger the load error
    }
}

// Simple listener that handles DocumentLoadErrorEvent.
class LoadErrorListener : IEventListener
{
    public void HandleEvent(Event @event)
    {
        // The event we receive is a DocumentLoadErrorEvent.
        var loadError = @event as DocumentLoadErrorEvent;
        if (loadError == null) return;

        Console.WriteLine("⚠️  Resource could not be loaded.");
        Console.WriteLine($"  Bubbles   : {loadError.Bubbles}");
        Console.WriteLine($"  Cancelable: {loadError.Cancelable}");
        Console.WriteLine($"  Column    : {loadError.ColNo}");

        // Prevent any default handling and stop further propagation.
        loadError.StopPropagation();
        loadError.StopImmediatePropagation();
    }
}
