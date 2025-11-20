using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and extensions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <video> element inside the root <svg>.
        //    VideoElementBuilder implements ISVGElementBuilder & IGlobalEventAttributeSetter.
        var videoBuilder = svgDoc.RootElement()
                                 .AddChild<VideoElementBuilder>()   // create <video>
                                 .WithAttribute("width", 320)
                                 .WithAttribute("height", 240)
                                 .WithAttribute("src", "sample.mp4")
                                 // 3. Attach the ondurationchange handler.
                                 .OnDurationChange("onVideoDurationChange(event)");

        // 4. (Optional) Add a simple script element that defines the handler.
        svgDoc.RootElement()
              .AddChild<ScriptElementBuilder>()
              .WithCData(@"
                function onVideoDurationChange(evt) {
                    console.log('Video duration changed to: ' + evt.target.duration);
                }
              ");

        // 5. Save the SVG.
        svgDoc.Save("video-with-ondurationchange.svg");
    }
}
