using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;          // for Color, Paint, BlendMode, etc.

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svg = new SVGDocument();

        // ------------------------------------------------------------
        // 1. Define a filter named "myBlend"
        // ------------------------------------------------------------
        svg.Root.AddFilter(filter =>
        {
            // Inside the <filter> we add a single <feBlend> primitive.
            // The overload we use is the one that takes a configure action,
            // so we can keep the call short – all optional parameters are null.
            filter.AddFeBlend(
                blendMode: BlendMode.Normal,               // blend mode
                @in: "SourceGraphic",                       // first input
                @in2: "BackgroundImage",                    // second input
                result: "blendResult",                      // name of the result
                x: null, y: null, width: null, height: null,
                fill: null, stroke: null, id: null,
                extend: null);                              // no extra configuration
        });

        // ------------------------------------------------------------
        // 2. Use the filter on a simple rectangle
        // ------------------------------------------------------------
        svg.Root
            .Rect(20, 20, 200, 120)          // <rect x="20" y="20" width="200" height="120"/>
            .Fill(Color.Red)                 // fill colour
            .Filter(f => f.Url("#myBlend")); // set filter attribute to the defined filter

        // Save the SVG file
        svg.Save("filter_example.svg");
    }
}
