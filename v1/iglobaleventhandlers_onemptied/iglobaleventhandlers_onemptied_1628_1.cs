using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <audio> element.
        // (Replace the path with your own SVG file.)
        SvgDocument doc = new SvgDocument("sample-with-audio.svg");

        // Find the first <audio> element – it implements IGlobalEventHandlers.
        SvgAudioElement audio = doc.GetElementsByTagName("audio")[0] as SvgAudioElement;
        if (audio == null)
        {
            Console.WriteLine("No <audio> element found.");
            return;
        }

        // Subscribe to the OnEmptied event.
        audio.OnEmptied += Audio_OnEmptied;

        // Trigger loading of the media (Aspose.SVG does not play media,
        // but loading the resource will cause the event to fire when it becomes empty).
        // In a real scenario the event fires when the media finishes loading
        // and the resource is cleared.
        audio.Load();   // forces the element to initialise its media resource

        // Keep the console open long enough to see the event (if it fires).
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate.
    private static void Audio_OnEmptied(object sender, DOMEventArgs e)
    {
        Console.WriteLine("OnEmptied event raised – the audio resource is now empty.");
    }
}
