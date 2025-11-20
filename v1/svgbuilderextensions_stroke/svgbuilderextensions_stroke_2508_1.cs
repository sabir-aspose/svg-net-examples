using System.Drawing;                     // for Color
using Aspose.Svg;                         // core namespace
using Aspose.Svg.Builder;                 // builder extensions
using Aspose.Svg.Rendering;               // for LengthType

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document.
        var svg = new SvgDocument();

        // 2️⃣ Build a <rect> element.
        var rectBuilder = svg.Root
            .CreateElement("rect")                     // start a <rect>
            .SetAttribute("x", 10)                     // position
            .SetAttribute("y", 10)
            .SetAttribute("width", 180)
            .SetAttribute("height", 100)
            .Fill(Color.LightYellow)                   // fill colour
            .Stroke(Color.Black)                       // ← solid colour stroke
            .StrokeWidth(4, LengthType.Px)             // stroke width
            .StrokeLineCap(StrokeLineCap.Butt)         // optional style
            .StrokeLineJoin(StrokeLineJoin.Miter);

        // 3️⃣ Append the built element to the SVG root.
        svg.Root.AppendChild(rectBuilder.Build());

        // 4️⃣ Save the SVG file.
        svg.Save("rectangle.svg");
    }
}
