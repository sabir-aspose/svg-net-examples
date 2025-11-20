using System;
using Aspose.Svg;                // Core SVG types
using Aspose.Svg.Dom;            // DOM interfaces (IGlobalEventHandlers, DOMEventHandler)

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <video> element (or any element that implements IGlobalEventHandlers)
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. Find the element – here we simply take the first <video> element.
        //    All SVGElement objects implement IGlobalEventHandlers, so we can cast safely.
        var video = (IGlobalEventHandlers)doc.RootElement.GetElementsByTagName("video")[0];

        // 3. Subscribe to the OnStalled event
        video.OnStalled += Video_OnStalled;

        // 4. (Optional) Trigger the event manually for demonstration.
        //    In real usage the event is raised by the rendering engine when the media stalls.
        //    Here we invoke the delegate directly to show the handler works.
        video.OnStalled?.Invoke(video, EventArgs.Empty);

        // 5. Clean‑up
        video.OnStalled -= Video_OnStalled;
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Video_OnStalled(object sender, EventArgs e)
    {
        Console.WriteLine("The media element has stalled – no more data is arriving.");
    }
}
