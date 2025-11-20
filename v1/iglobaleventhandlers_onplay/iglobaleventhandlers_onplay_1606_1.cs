using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> (or <audio>) element.
        var doc = new SVGDocument("sample-with-video.svg");

        // Find the first media element – here we assume it is a <video>.
        // All media elements implement IGlobalEventHandlers.
        var video = doc.RootElement.GetElementsByTagName("video")[0] as IGlobalEventHandlers;

        // Attach a handler to the OnPlay event.
        video.OnPlay += (sender, args) =>
        {
            Console.WriteLine("Play event fired for element: " + ((ISvgElement)sender).Id);
        };

        // Normally the SVG renderer would start playback, which triggers OnPlay.
        // For this demo we just invoke the event manually to show the handler works.
        // (In real usage the renderer or a browser engine would fire it.)
        video.OnPlay?.Invoke(video, new DOMEvent());

        // Keep console open.
        Console.ReadKey();
    }
}
