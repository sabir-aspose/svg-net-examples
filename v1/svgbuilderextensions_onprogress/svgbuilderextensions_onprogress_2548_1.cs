using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.Dom;              // SVG DOM classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <video> element inside the root <svg>.
        //    The VideoElementBuilder implements ISVGElementBuilder &
        //    IGlobalEventAttributeSetter, so we can call OnProgress().
        var videoBuilder = new VideoElementBuilder(svgDoc.Root)
            .SetAttribute("width", 320)
            .SetAttribute("height", 240)
            .SetAttribute("src", "sample.mp4")
            // 3. Attach a JavaScript handler for the onprogress event.
            .OnProgress(@"function(e) {
                             console.log('Video loading progress: ' + e.loaded);
                         }");

        // 4. Finish building – the builder adds the element to the document.
        videoBuilder.Build();

        // 5. Save the SVG (optional – just to see the result).
        svgDoc.Save("video_with_progress.svg");
    }
}
