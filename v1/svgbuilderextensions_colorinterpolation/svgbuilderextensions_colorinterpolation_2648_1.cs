using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the builder extensions
using Aspose.Svg.Drawing;   // for the ColorInterpolation enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a rectangle and set its colour‑interpolation to SRGB.
        svgDoc.Root()
              .AddRect(10, 10, 180, 100)          // x, y, width, height
              .Fill("url(#grad1)")                // use a gradient fill (defined later)
              .ColorInterpolation(ColorInterpolation.SRGB); // <-- the API we are demonstrating

        // 3. Define a simple linear gradient that will be used by the rectangle.
        svgDoc.Root()
              .AddDefs()
              .AddLinearGradient("grad1", 0, 0, 1, 0)
              .AddStop(0.0, "red")
              .AddStop(1.0, "blue");

        // 4. Save the SVG file.
        svgDoc.Save("output.svg");
    }
}
