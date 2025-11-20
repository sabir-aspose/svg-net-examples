using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Obtain a builder for a <video> element.
        //    (Any builder that implements ISVGElementBuilder & IGlobalEventAttributeSetter works.)
        var videoBuilder = svgDoc.RootElement()
                                 .Element("video");   // returns a builder

        // 3. Set the onplay event using the extension method.
        videoBuilder = videoBuilder.OnPlay("handleVideoPlay();");

        // 4. (Optional) add other attributes – this part is not shown in the
        //    documentation but would normally be done with other builder methods.
        //    videoBuilder.Attribute("src", "sample.mp4")
        //                .Attribute("width", "640")
        //                .Attribute("height", "360");

        // 5. Build the element and add it to the document.
        svgDoc.RootElement().AppendChild(videoBuilder.Build());

        // 6. Save the SVG file.
        svgDoc.Save("video.svg");
    }
}
