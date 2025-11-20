using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a media element (audio/video)
        Document doc = new Document("sample.svg");

        // Subscribe to the OnDurationChange event
        doc.OnDurationChange += (sender, args) =>
        {
            Console.WriteLine("The media duration has changed.");
        };

        // Any further processing that may trigger the event,
        // e.g., rendering, saving, or playing the media.
        // For the demo we simply save the document again.
        doc.Save("output.svg");
    }
}
