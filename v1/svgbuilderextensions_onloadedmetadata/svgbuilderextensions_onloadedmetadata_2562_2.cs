using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Builder;         // Builder and extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <video> element and attach an onloadedmetadata handler.
        //    The builder implements ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    therefore the extension method is available.
        var videoBuilder = new SvgElementBuilder("video")
                               .OnLoadedMetadata(
                                   "function(){ console.log('metadata loaded'); }");

        // 3. Add the built element to the SVG document.
        svgDoc.RootElement().AppendChild(videoBuilder.Build());

        // 4. Save the SVG file – the generated <video> tag now contains the
        //    onloadedmetadata attribute.
        svgDoc.Save("video-with-metadata.svg");
    }
}
