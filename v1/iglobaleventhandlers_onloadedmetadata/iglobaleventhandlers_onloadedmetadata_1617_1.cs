using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> element.
        // (Any SVG file is fine – the example only shows how to attach the handler.)
        var doc = new SVGDocument("sample-with-video.svg");

        // The <video> element implements IGlobalEventHandlers.
        // Find the first <video> node in the document.
        var video = doc.RootElement.GetElementsByTagName("video")[0] as IGlobalEventHandlers;

        if (video != null)
        {
            // Subscribe to the OnLoadedMetadata event.
            video.OnLoadedMetadata += Video_OnLoadedMetadata;
        }

        // Render or otherwise process the document – the event will be raised
        // when the video metadata is loaded.
        // For the purpose of this demo we just save the document again.
        doc.Save("output.svg");
    }

    // Event handler that matches the DOMEventHandler delegate signature.
    private static void Video_OnLoadedMetadata(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Metadata for the video element has been loaded.");
        // You can inspect e.Target, e.Type, etc., if needed.
    }
}
