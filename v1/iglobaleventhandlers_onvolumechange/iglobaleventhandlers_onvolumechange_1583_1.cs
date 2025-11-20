using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;             // DOM types (IGlobalEventHandlers, DOMEventHandler)

class Program
{
    static void Main()
    {
        // Load an SVG that contains an <audio> element.
        // (Replace the path with your own SVG file.)
        var doc = new SvgDocument("sample-with-audio.svg");

        // Find the first <audio> element – it implements IGlobalEventHandlers.
        var audio = doc.RootElement.GetElementsByTagName("audio")[0] as IGlobalEventHandlers;
        if (audio == null)
        {
            Console.WriteLine("No <audio> element found.");
            return;
        }

        // Attach a handler for the volume‑change event.
        audio.OnVolumeChange += new DOMEventHandler(OnAudioVolumeChanged);

        // At this point any change of the audio element’s volume
        // (e.g. via script: audioElement.volume = 0.5) will trigger the handler.
        Console.WriteLine("Volume‑change handler attached. Press any key to exit.");
        Console.ReadKey();
    }

    // The method that will be called when the volume changes.
    private static void OnAudioVolumeChanged(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Audio volume changed!");
    }
}
