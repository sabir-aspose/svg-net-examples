using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> element (or any element that implements IGlobalEventHandlers)
        var doc = new SVGDocument("media.svg");

        // Find the first <video> element – it implements IGlobalEventHandlers
        var video = doc.GetElementsByTagName("video")[0] as IGlobalEventHandlers;
        if (video == null)
        {
            Console.WriteLine("No video element found.");
            return;
        }

        // Subscribe to the OnSeeking event
        video.OnSeeking += OnVideoSeeking;

        // (In a real scenario the SVG renderer would start playback and fire the event.
        //  Here we just demonstrate the subscription – the handler will be called
        //  automatically when the SVG engine seeks the media.)
        Console.WriteLine("Handler attached – run the SVG renderer to see the event.");
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnVideoSeeking(object sender, EventArgs e)
    {
        Console.WriteLine("Video is seeking to a new position.");
    }
}
