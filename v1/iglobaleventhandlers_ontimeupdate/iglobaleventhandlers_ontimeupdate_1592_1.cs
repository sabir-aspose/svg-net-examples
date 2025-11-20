using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> (or <audio>) element with id="myMedia"
        var document = new SVGDocument("media.svg");

        // Find the element that will raise the time‑update event
        var mediaElement = document.GetElementById("myMedia") as IGlobalEventHandlers;
        if (mediaElement == null)
        {
            Console.WriteLine("Element with id='myMedia' does not implement IGlobalEventHandlers.");
            return;
        }

        // Subscribe to the OnTimeUpdate event
        mediaElement.OnTimeUpdate += Media_OnTimeUpdate;

        // Start playback – the actual start method depends on the SVG engine.
        // Here we simply render the document; the engine will fire the event while
        // the media is playing.
        document.Render("output.png");
    }

    // Event handler that will be called each time the media time changes
    private static void Media_OnTimeUpdate(object sender, DOMEvent e)
    {
        // The DOMEvent does not expose the current time directly in the API,
        // but you can use it to trigger any custom logic.
        Console.WriteLine("TimeUpdate event fired for element: " + ((ISvgElement)sender).Id);
    }
}
