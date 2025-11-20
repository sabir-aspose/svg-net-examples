using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG that contains a media element is fine)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element implements IGlobalEventHandlers
        var root = doc.RootElement as IGlobalEventHandlers;
        if (root == null)
        {
            Console.WriteLine("Root element does not support global event handlers.");
            return;
        }

        // Subscribe to the OnRateChange event
        root.OnRateChange += OnRateChanged;

        // (Optional) Change the playback rate programmatically to see the handler fire.
        // This requires a media element; here we just illustrate the call.
        // var media = doc.GetElementById("myVideo") as IHTMLMediaElement;
        // media?.SetPlaybackRate(2.0);   // hypothetical – triggers OnRateChange

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnRateChanged(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Playback rate has changed.");
    }
}
