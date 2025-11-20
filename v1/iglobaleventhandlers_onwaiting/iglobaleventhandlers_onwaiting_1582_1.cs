using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> (or <audio>) element.
        var doc = new SvgDocument("sample.svg");

        // Find the media element – here we assume it has id="myVideo".
        // Any element that implements IGlobalEventHandlers can be used.
        var mediaElement = doc.GetElementById("myVideo") as IGlobalEventHandlers;
        if (mediaElement == null)
        {
            Console.WriteLine("Element with id 'myVideo' does not support global events.");
            return;
        }

        // Subscribe to the OnWaiting event.
        mediaElement.OnWaiting += Media_OnWaiting;

        // (Optional) Start playback – the library will trigger OnWaiting
        // automatically when the video needs to buffer.
        // For the purpose of this minimal example we just keep the app alive.
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that will be called when the media element is waiting for data.
    private static void Media_OnWaiting(object sender, DOMEventArgs e)
    {
        Console.WriteLine("OnWaiting event fired – media is buffering.");
    }
}
