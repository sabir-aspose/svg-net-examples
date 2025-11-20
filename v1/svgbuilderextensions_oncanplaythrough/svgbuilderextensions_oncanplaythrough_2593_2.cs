using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Builder;             // Builder‑API and extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Start building a <video> element.
        //    SvgElementBuilder implements ISVGElementBuilder & IGlobalEventAttributeSetter.
        var videoBuilder = new SvgElementBuilder("video")
            .SetAttribute("src", "sample.mp4")
            .SetAttribute("width", "640")
            .SetAttribute("height", "360")
            // 3. Attach the oncanplaythrough handler.
            .OnCanPlayThrough(
                "console.log('Video can play through without buffering');");

        // 4. Add the built element to the SVG document.
        svgDoc.RootElement().AppendChild(videoBuilder.Build());

        // 5. Save the SVG file.
        svgDoc.Save("video-with-event.svg");
    }
}
