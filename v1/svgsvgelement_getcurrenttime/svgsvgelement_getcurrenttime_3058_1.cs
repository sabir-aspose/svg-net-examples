using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Dom;            // DOM types (SVGSVGElement, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG file (the file must contain an <svg> root element)
        var doc = new SvgDocument("sample.svg");

        // The root element of an SVG document is an SVGSVGElement.
        // Cast the generic INode to the concrete type to access SVG‑specific members.
        var svgRoot = (SVGSVGElement)doc.RootElement;

        // Query the current timeline position (seconds).
        float currentTime = svgRoot.GetCurrentTime();

        Console.WriteLine($"Current SVG time: {currentTime} s");

        // (Optional) Seek to a different time – e.g., 2.5 seconds.
        svgRoot.SetCurrentTime(2.5f);
        Console.WriteLine($"Time after seeking: {svgRoot.GetCurrentTime()} s");
    }
}
