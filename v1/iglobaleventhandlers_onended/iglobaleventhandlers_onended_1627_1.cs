using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <video> element with id="myVideo"
        var doc = new SVGDocument("sample.svg");

        // Find the element that implements IGlobalEventHandlers
        var video = doc.GetElementById("myVideo") as IGlobalEventHandlers;
        if (video == null)
        {
            Console.WriteLine("Element not found or does not support global events.");
            return;
        }

        // Subscribe to the OnEnded event
        video.OnEnded += Video_OnEnded;

        // (In a real scenario the SVG renderer would start playback.
        //  Here we just keep the console alive to illustrate the subscription.)
        Console.WriteLine("Handler attached – press any key to exit.");
        Console.ReadKey();
    }

    // Event handler that will be called when the video finishes playing
    private static void Video_OnEnded(object sender, DOMEvent e)
    {
        Console.WriteLine("Video playback has ended.");
    }
}
