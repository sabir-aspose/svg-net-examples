using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Add a <video> element to the root and obtain its builder.
        //    The builder implements ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    therefore the OnSeeked extension is available.
        var videoBuilder = svgDoc.RootElement()
                                 .AddElement("video");   // returns a builder

        // 3. Set the onseeked handler (and a few other attributes for completeness).
        videoBuilder
            .OnSeeked("function(){ console.log('Seek operation completed'); }")
            .SetAttribute("src", "sample.mp4")
            .SetAttribute("width", "640")
            .SetAttribute("height", "360")
            .SetAttribute("controls", "true");

        // 4. Save the SVG file – the generated <video> element now contains the onseeked attribute.
        svgDoc.Save("video_with_onseeked.svg");
    }
}
