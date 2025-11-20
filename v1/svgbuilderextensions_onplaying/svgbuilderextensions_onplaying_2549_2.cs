using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder.
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a <video> element to the root.
        //    The builder returned by AddVideo implements both
        //    ISVGElementBuilder and IGlobalEventAttributeSetter.
        var videoBuilder = docBuilder.Root()
                                      .AddVideo()
                                      .SetAttribute("width", "320")
                                      .SetAttribute("height", "240")
                                      .SetAttribute("src", "sample.mp4");

        // 3. Attach a JavaScript handler that runs when the video starts
        //    playing after a pause or buffering.
        videoBuilder.OnPlaying("console.log('Video is now playing');");

        // 4. Finish the document and save it.
        var svgDocument = docBuilder.Build();
        svgDocument.Save("video_with_onplaying.svg");
    }
}
