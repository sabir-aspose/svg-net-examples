using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <video> element.
        //    The builder implements ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    therefore we can call OnCanPlay on it.
        var videoBuilder = new SvgVideoElementBuilder()
            .SetAttribute("src", "sample.mp4")          // source of the video
            .SetAttribute("width", "640")
            .SetAttribute("height", "360")
            // 3. Attach a JavaScript handler that runs when the video can start playing.
            .OnCanPlay("console.log('Video is ready to play');");

        // 4. Add the built element to the SVG document.
        svgDoc.RootElement.AppendChild(videoBuilder.Build());

        // 5. Save the SVG file.
        svgDoc.Save("video_with_oncanplay.svg");
    }
}
