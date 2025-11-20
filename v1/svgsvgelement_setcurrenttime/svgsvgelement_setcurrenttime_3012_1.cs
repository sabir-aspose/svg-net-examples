using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any file that contains an <svg> root)
        var doc = new SVGDocument("sample.svg");

        // 2. The root element is an SVGSVGElement
        var svgRoot = (SVGSVGElement)doc.RootElement;

        // 3. Show the time before we change anything (normally 0)
        Console.WriteLine($"Current time before: {svgRoot.GetCurrentTime()} s");

        // 4. Jump the timeline to 3.5 seconds
        svgRoot.SetCurrentTime(3.5f);

        // 5. Verify the new time
        Console.WriteLine($"Current time after SetCurrentTime: {svgRoot.GetCurrentTime()} s");

        // (Optional) render or save the document at this new time
        // doc.Save("output.svg");
    }
}
