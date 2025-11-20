using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <video> or <audio> element.
        var doc = new SVGDocument("media.svg");

        // 2. Find the media element (here we assume the first <video> element).
        var video = doc.RootElement.GetElementsByTagName("video")[0] as IGlobalEventHandlers;
        if (video == null)
        {
            Console.WriteLine("No <video> element found.");
            return;
        }

        // 3. Subscribe to the OnCanPlayThrough event.
        video.OnCanPlayThrough += Video_OnCanPlayThrough;

        // 4. (Optional) Trigger rendering – this forces the document to be processed,
        //    which in turn will raise the media‑related events when appropriate.
        var renderer = new Aspose.Svg.Rendering.SvgRenderer();
        renderer.Render(doc, "output.png");

        Console.WriteLine("Rendering finished. Check console for event output.");
    }

    // 5. Event handler – matches the DOMEventHandler delegate signature.
    private static void Video_OnCanPlayThrough(object sender, DOMEventArgs e)
    {
        Console.WriteLine("The video can now play through without buffering.");
    }
}
