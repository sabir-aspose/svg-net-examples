using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the builder extensions

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <video> element and attach an onsuspend handler.
        //    Any builder that implements IGlobalEventAttributeSetter can be used.
        var video = SvgBuilder
                        .CreateVideo()                                 // creates a video‑element builder
                        .OnSuspend("console.log('Media loading suspended');") // <-- our OnSuspend call
                        .Build();                                      // materialises the element

        // 3. Add the video element to the SVG root.
        svgDoc.RootElement.AppendChild(video);

        // 4. Save the resulting SVG file.
        svgDoc.Save("output.svg");
    }
}
