// The JavaScript that will run when the playback rate changes
const string js = "function(evt){ console.log('Rate changed to', evt.target.playbackRate); }";

// Build an SVG document that contains a <video> element with the onratechange handler
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a document builder
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a <video> element (the builder implements ISVGElementBuilder &
        //    IGlobalEventAttributeSetter, therefore the extension method is available)
        docBuilder
            .AddVideo()
                .Width(320)
                .Height(240)
                .Href("sample.mp4")
                // 3. Attach the onratechange handler
                .OnRateChange(js)
            .Parent()               // go back to the document builder
            .Build()                // produce the SvgDocument
            .Save("output.svg");    // write the SVG file
    }
}
