using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> (or <audio>) element.
        var doc = new SVGDocument("sample.svg");

        // Find the first media element – it implements IGlobalEventHandlers.
        var media = doc.RootElement.GetElementsByTagName("video")[0] as IGlobalEventHandlers;
        if (media == null) return;

        // Subscribe to the OnCanplay event.
        media.OnCanplay += Media_OnCanplay;

        // Trigger the SVG processing (e.g., render to PNG) so the event can fire.
        // The rendering step forces the internal media engine to evaluate the element.
        var renderer = new Aspose.Svg.Rendering.SvgRenderer();
        renderer.Render(doc, "output.png");
    }

    // Event handler that matches the DOMEventHandler delegate signature.
    private static void Media_OnCanplay(object sender, DOMEventArgs e)
    {
        Console.WriteLine("The SVG media element is ready to play (canplay event).");
    }
}
