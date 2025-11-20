using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder.
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a <video> element (width/height are optional here).
        var videoBuilder = docBuilder
            .AddVideo()
                .SetAttribute("xlink:href", "sample.mp4")
                .SetAttribute("width", "640")
                .SetAttribute("height", "360")

                // 3. Attach the onpause handler.
                .OnPause("handlePause()");   // JavaScript function defined later

        // 4. Optionally add the script that implements the handler.
        docBuilder.AddScript()
                  .SetContent(@"
                      function handlePause() {
                          console.log('Video paused');
                      }
                  ");

        // 5. Build the SVG document and save it.
        using (var svgDoc = docBuilder.Build())
        {
            svgDoc.Save("video-with-onpause.svg");
        }

        Console.WriteLine("SVG file created.");
    }
}
