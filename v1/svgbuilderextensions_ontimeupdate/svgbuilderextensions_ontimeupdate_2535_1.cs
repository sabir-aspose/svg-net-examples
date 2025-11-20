using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new Document();

        // 2. Build a <video> element with the fluent builder.
        //    The builder implements ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    so the OnTimeUpdate extension is available.
        var videoBuilder = doc.RootElement()
                               .CreateElement("video")
                               .SetAttribute("src", "sample.mp4")
                               .SetAttribute("width", "640")
                               .SetAttribute("height", "360")
                               // 3. Attach the ontimeupdate handler.
                               .OnTimeUpdate(
                                   "function(){ console.log('Current time: ' + this.currentTime); }");

        // 4. Append the built element to the document.
        doc.RootElement().AppendChild(videoBuilder.Build());

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("video-with-ontimeupdate.svg");
    }
}
