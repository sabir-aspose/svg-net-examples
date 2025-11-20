using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build the root <svg> element.
        svgDoc.RootElementBuilder()
            // 3. Add an <audio> element inside the SVG.
            .AddAudio(audio =>
            {
                // 4. Set the source of the audio file.
                audio.Href("sample.mp3");

                // 5. Attach a JavaScript handler that runs when playback ends.
                audio.OnEnded("alert('Audio finished');");
            })
            // 6. (optional) close the <svg> element builder chain.
            .Build();

        // 7. Save the SVG to a file.
        svgDoc.Save("audio_with_onended.svg");
    }
}
