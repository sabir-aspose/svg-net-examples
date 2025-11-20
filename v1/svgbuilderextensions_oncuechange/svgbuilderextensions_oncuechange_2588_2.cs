using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SvgDocument();

        // Build a <video> element and attach an oncuechange handler
        var video = doc.RootElement
            .AddChild<SvgVideoElementBuilder>()
            .SetAttribute("width", "640")
            .SetAttribute("height", "360")
            // The following line is illustrative – it works only if OnCueChange exists
            .OnCueChange("handleCueChange(event);")
            .Build();

        // Save the SVG
        doc.Save("video-with-cuechange.svg");
    }
}
