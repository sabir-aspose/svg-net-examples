using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Obtain a document‑level builder.
        var docBuilder = new SvgDocumentBuilder(svgDoc);

        // 3. Add an <audio> element and attach the onloadeddata handler.
        docBuilder.Root()
                  .AddElement("audio", audio => audio
                      // Set the JavaScript that runs when the audio data is loaded.
                      .OnLoadedData("console.log('Audio data has been loaded');")
                      // (Optional) other attributes – shown for completeness.
                      .SetAttribute("src", "sample.mp3")
                      .SetAttribute("autoplay", "true"));

        // 4. Save the resulting SVG.
        svgDoc.Save("audio_with_onloadeddata.svg");
    }
}
