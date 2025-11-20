using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // ClipPathBuilder lives here
using Aspose.Svg.Saving;           // optional – for saving the SVG

class Program
{
    static void Main()
    {
        // 1️⃣ Create a ClipPathBuilder and define an ellipse
        var clipBuilder = new ClipPathBuilder()
            .Ellipse(
                radiusX: 60,          // horizontal radius
                radiusY: 40,          // vertical radius
                centerX: 120,         // centre X
                centerY: 80,          // centre Y
                type: LengthType.Px   // unit (pixels)
            );

        // 2️⃣ Build the CSS clip‑path value
        string clipPathValue = clipBuilder.Build();
        Console.WriteLine($"clip-path: {clipPathValue}");

        // 3️⃣ Apply the clip‑path to an SVG element (e.g., a rectangle)
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "150");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("clip-path", $"url('#myClip')");

        // 4️⃣ Define the <clipPath> element that uses the same ellipse
        var clipPath = doc.CreateElement("clipPath");
        clipPath.SetAttribute("id", "myClip");
        var ellipse = doc.CreateElement("ellipse");
        ellipse.SetAttribute("cx", "120");
        ellipse.SetAttribute("cy", "80");
        ellipse.SetAttribute("rx", "60");
        ellipse.SetAttribute("ry", "40");
        clipPath.AppendChild(ellipse);

        // 5️⃣ Assemble the SVG tree
        doc.RootElement.AppendChild(clipPath);
        doc.RootElement.AppendChild(rect);

        // 6️⃣ Save (optional)
        doc.Save("EllipseClipPath.svg", new SvgSaveOptions(SvgFileFormat.Svg));
    }
}
