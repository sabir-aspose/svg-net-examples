using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> (or <audio>) element.
        // The file must be present on disk – replace the path with your own.
        SVGDocument doc = new SVGDocument("sample.svg");

        // Locate the first <video> element.
        // All SVG elements inherit from Node, so we can query by tag name.
        var videoNode = doc.RootElement.GetElementsByTagName("video")[0];

        // Cast the node to IGlobalEventHandlers – the interface is implemented
        // by media elements that can raise global events such as pause.
        if (videoNode is IGlobalEventHandlers videoWithEvents)
        {
            // Subscribe to the OnPause event.
            videoWithEvents.OnPause += Video_OnPause;

            // At this point the handler is ready.
            // When the SVG is displayed in a viewer and the user pauses the video,
            // the Video_OnPause method will be invoked.
        }
    }

    // This method matches the DOMEventHandler delegate signature.
    private static void Video_OnPause(object sender, DOMEventArgs e)
    {
        Console.WriteLine("The SVG media element has been paused.");
    }
}
