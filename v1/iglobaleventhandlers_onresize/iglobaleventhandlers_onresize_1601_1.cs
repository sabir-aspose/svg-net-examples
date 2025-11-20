using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var svgDoc = new SVGDocument("sample.svg");

        // 2. The root <svg> element implements IGlobalEventHandlers
        var root = svgDoc.RootElement;

        // 3. Subscribe to the OnResize event
        root.OnResize += (sender, args) =>
        {
            Console.WriteLine("The SVG viewport has been resized.");
        };

        // 4. Change the viewport size – this will trigger the event
        root.SetAttribute("width", "800");
        root.SetAttribute("height", "600");

        // 5. Save the modified SVG (the event handler is only for illustration)
        svgDoc.Save("output.svg");
    }
}
