using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Build a <video> element and attach an onloadstart handler
        var videoBuilder = doc.Root
            .AddElement("video")                 // create <video>
            .SetAttribute("width", "320")
            .SetAttribute("height", "240")
            .SetAttribute("src", "sample.mp4")
            .OnLoadStart("console.log('Video load started');"); // <-- our call

        // Append the built element to the document
        doc.Root.AppendChild(videoBuilder.Build());

        // Save the SVG (optional – just to see the result)
        doc.Save("video-with-onloadstart.svg");
    }
}
