using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <video> element with a source and an onstalled handler.
        var videoBuilder = new SvgVideoElementBuilder()
            .SetAttribute("width", "320")
            .SetAttribute("height", "240")
            .SetAttribute("src", "sample.mp4")
            // 3. Attach the onstalled JavaScript code.
            .OnStalled("function(){ alert('Media transfer stalled!'); }");

        // 4. Append the built element to the root <svg>.
        svgDoc.RootElement.AppendChild(videoBuilder.Build());

        // 5. Save the SVG file.
        svgDoc.Save("video_with_onstalled.svg");
        Console.WriteLine("SVG saved.");
    }
}
