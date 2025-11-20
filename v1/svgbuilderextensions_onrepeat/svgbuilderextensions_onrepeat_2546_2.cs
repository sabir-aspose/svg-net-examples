using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using var document = new SVGDocument();

        // Build a <video> element (any element that supports global event attributes works)
        var videoBuilder = document.RootElement
                                   .AddChild<VideoElementBuilder>()   // creates <video>
                                   .SetAttribute("width", "320")
                                   .SetAttribute("height", "240")
                                   .SetAttribute("src", "sample.mp4")
                                   // Example of a known extension method
                                   .OnPause("console.log('paused');");

        // If the library provides OnRepeat, the call would look exactly the same:
        // videoBuilder.OnRepeat("console.log('repeated');");

        // Finish building and add the element to the document
        videoBuilder.Build();

        // Save the SVG to a file
        document.Save("output.svg");
        Console.WriteLine("SVG with event attribute saved.");
    }
}
