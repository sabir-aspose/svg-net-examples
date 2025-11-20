using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svg = new SvgDocument();

        // Build a <rect> element and set its “color” attribute
        new SvgRectElementBuilder(svg)               // builder for <rect>
            .X(20)                                    // x‑position
            .Y(20)                                    // y‑position
            .Width(150)                               // width
            .Height(80)                               // height
            // 1️⃣  Pass a Color instance directly
            .Color(new Color(255, 0, 0))              // red (RGB)
            // 2️⃣  Or configure the color with a delegate
            //.Color(cb => cb.Rgb(0, 128, 255))       // blue‑green
            .Build();                                 // creates the element

        // Save the SVG file
        svg.Save("rectangle.svg");
    }
}
