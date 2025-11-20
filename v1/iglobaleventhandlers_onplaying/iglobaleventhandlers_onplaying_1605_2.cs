using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load or create an SVG document.
        var doc = new SVGDocument();

        // 2. Create a <video> element (any element that implements IGlobalEventHandlers works).
        var video = (SVGElement)doc.CreateElement("video");
        video.SetAttribute("src", "sample.mp4");
        video.SetAttribute("width", "320");
        video.SetAttribute("height", "240");

        // 3. Attach a handler to the OnPlaying event.
        //    The element implements IGlobalEventHandlers, so we can cast to that interface.
        var globalHandlers = (IGlobalEventHandlers)video;
        globalHandlers.OnPlaying += (sender, args) =>
        {
            Console.WriteLine("The video has started playing.");
        };

        // 4. Add the element to the SVG tree.
        doc.RootElement.AppendChild(video);

        // 5. (Optional) Save the SVG – the handler will be active when the SVG is rendered
        //    in a viewer that supports media playback.
        doc.Save("output.svg");
    }
}
