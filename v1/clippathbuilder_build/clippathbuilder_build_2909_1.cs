using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class ClipPathDemo
{
    static void Main()
    {
        // 1. Build the clip‑path string: a circle with radius 50 px,
        //    centered at (100, 100) in the user coordinate system.
        string clipPathValue = new ClipPathBuilder()
                                   .Circle(radius: 50, centerX: 100, centerY: 100)
                                   .Build();

        // 2. Create a new SVG document.
        var document = new SvgDocument();

        // 3. Define a <clipPath> element that holds the built value.
        var clipPathElement = document.CreateElement("clipPath");
        clipPathElement.SetAttribute("id", "myClip");
        // The built string can be used directly as the value of the "clip-path" attribute.
        clipPathElement.SetAttribute("clip-path", clipPathValue);
        document.RootElement.AppendChild(clipPathElement);

        // 4. Add a rectangle that will be clipped by the defined clipPath.
        var rect = document.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "steelblue");
        // Reference the clipPath by URL syntax.
        rect.SetAttribute("clip-path", "url(#myClip)");
        document.RootElement.AppendChild(rect);

        // 5. Save the SVG.
        document.Save("ClipPathExample.svg");
        Console.WriteLine("SVG saved – clip‑path value: " + clipPathValue);
    }
}
