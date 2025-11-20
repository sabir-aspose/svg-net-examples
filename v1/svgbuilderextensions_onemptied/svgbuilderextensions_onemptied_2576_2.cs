using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Obtain a builder for a <audio> element.
        //    The concrete builder type implements ISVGElementBuilder
        //    and IGlobalEventAttributeSetter, which is required by OnEmptied.
        var audioBuilder = svgDoc.RootElement()
                                 .AddElement("audio");   // builder for <audio>

        // 3. Set the onemptied handler (JavaScript alert in this case).
        audioBuilder.OnEmptied("alert('The audio source has been emptied');");

        // 4. (Optional) Add other attributes – these calls are typical but
        //    not part of the OnEmptied documentation, so they are shown only
        //    for completeness.
        audioBuilder.SetAttribute("src", "sample.mp3")
                    .SetAttribute("controls", "true");

        // 5. Save the resulting SVG.
        svgDoc.Save("audio_with_onemptied.svg");
    }
}
