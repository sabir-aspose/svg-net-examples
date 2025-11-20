using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // DOM classes (SvgDocument, DOMEventHandler)

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <video> or <audio> element.
        var doc = new SvgDocument("sample-with-media.svg");

        // Subscribe to the OnLoadedData event.
        // All objects that implement IGlobalEventHandlers expose this event,
        // here we attach it to the document root (you could also attach to a
        // specific element that contains the media).
        doc.OnLoadedData += OnLoadedDataHandler;

        // Trigger the loading process – calling Render forces the SVG
        // engine to process media elements and consequently fire the event.
        using (var renderer = new Aspose.Svg.Rendering.SvgRenderer())
        {
            renderer.Render(doc, "output.png");
        }
    }

    // The event handler that will be called when the media data is loaded.
    private static void OnLoadedDataHandler(object sender, DOMEventArgs e)
    {
        Console.WriteLine("OnLoadedData event fired.");
        // You can inspect the sender (the element that raised the event)
        // or perform any custom logic here.
    }
}
