using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Load an SVG file (any SVG that contains a timeline/animation)
        var doc = new Document("sample.svg");

        // Subscribe to the OnTimeUpdate event
        doc.OnTimeUpdate += Doc_OnTimeUpdate;

        // Advance the document’s clock – this will cause OnTimeUpdate to fire.
        // Here we set the current time to 2 seconds; you can call it repeatedly
        // in a loop or timer to see the event fire continuously.
        var svgRoot = (SvgSvgElement)doc.RootElement;
        svgRoot.SetCurrentTime(2.0f);   // uses SVGSVGElement.SetCurrentTime (seconds)

        // Keep the console open so we can see the output
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Doc_OnTimeUpdate(object sender, DOMEvent e)
    {
        // The event type is "timeupdate"
        Console.WriteLine($"TimeUpdate event fired at {DateTime.Now:HH:mm:ss.fff}");
    }
}
