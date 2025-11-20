using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> (or <audio>) element.
        // For the demo we just create an empty document – the event wiring works the same.
        var doc = new Document();

        // Subscribe to the OnPlay event.
        doc.OnPlay += Doc_OnPlay;

        // Simulate a play event – in a real scenario the SVG renderer
        // would raise this when the media starts.
        var playEvent = new DOMEvent("play", doc);
        doc.DispatchEvent(playEvent);
    }

    // Event handler that matches the DOMEventHandler delegate signature.
    private static void Doc_OnPlay(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Play event received from SVG document.");
        // You can inspect e.Target, e.Type, etc. here.
    }
}
