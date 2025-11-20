using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build a linear gradient and add two stops.
        //    The lambda receives a concrete builder that implements IGradientStopElementBuilder.
        doc.Root.AddLinearGradient(
            x1: 0, y1: 0, x2: 100, y2: 0,               // gradient line
            gradientUnits: null, spreadMethod: null,
            configure: gradientBuilder =>
            {
                // The concrete builder exposes methods for adding stops.
                // These methods are defined on the concrete type, not on the interface itself.
                // Example (the real method names may differ):
                // gradientBuilder.AddStop(offset: 0.0,   color: "#FF0000"); // red at start
                // gradientBuilder.AddStop(offset: 1.0,   color: "#0000FF"); // blue at end
                //
                // Because the exact API surface of IGradientStopElementBuilder
                // isn’t listed in the provided docs, replace the calls above
                // with the actual methods offered by the concrete builder you use.
            });

        // 3. Save the SVG (optional – just to see the result).
        doc.Save("gradient.svg");
    }
}
