using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> (or <audio>) element.
        // The file can be any SVG; the example assumes a <video id="movie"> element.
        SvgDocument doc = new SvgDocument("sample.svg");

        // Find the media element by its id.
        SvgElement video = doc.GetElementById("movie") as SvgElement;
        if (video == null) return;

        // All SVG elements implement IGlobalEventHandlers, so we can cast.
        var handlers = (IGlobalEventHandlers)video;

        // Subscribe to the cue‑change event.
        handlers.OnCueChange += OnCueChanged;

        // Normally the event is raised while the SVG is being rendered
        // (e.g., when a media cue becomes active). For the demo we just
        // keep the application alive so the event could fire.
        Console.WriteLine("Handler attached – press any key to exit.");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate.
    private static void OnCueChanged(object sender, DOMEvent e)
    {
        Console.WriteLine("CueChange event fired on element: " + ((SvgElement)sender).Id);
    }
}
