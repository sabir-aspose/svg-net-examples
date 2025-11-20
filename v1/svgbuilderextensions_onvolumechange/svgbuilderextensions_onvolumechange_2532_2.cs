using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder interfaces & extensions

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build an <audio> element with a source file.
        //    The concrete builder type (SvgAudioElementBuilder) implements
        //    ISVGElementBuilder and IGlobalEventAttributeSetter.
        var audioBuilder = new SvgAudioElementBuilder()
                               .Href("sample.mp3")                     // set the source
                               .OnVolumeChange("handleVolumeChange(evt)"); // <-- our call

        // 3. Build the element and add it to the document.
        var audioElement = audioBuilder.Build();
        svgDoc.RootElement.AppendChild(audioElement);

        // 4. (Optional) add a simple script that defines the handler.
        var script = new SvgScriptElement()
        {
            InnerText = @"
                function handleVolumeChange(evt) {
                    console.log('Volume changed to: ' + evt.target.volume);
                }
            "
        };
        svgDoc.RootElement.AppendChild(script);

        // 5. Save the SVG.
        svgDoc.Save("audio-with-volumechange.svg");
        Console.WriteLine("SVG file created.");
    }
}
