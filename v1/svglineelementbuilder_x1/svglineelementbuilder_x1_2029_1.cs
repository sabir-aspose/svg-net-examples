using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document (800 × 600 px)
        var document = new SvgDocument(800, 600);

        // 2️⃣ Build a <line> element:
        //    start point (x1 = 100 px), end point (x2 = 400 px)
        //    (y‑coordinates default to 0 because we only set X‑values here)
        var lineBuilder = new SVGLineElementBuilder()
                              .X1(100)          // x‑coordinate of the start point
                              .X2(400);         // x‑coordinate of the end point

        // 3️⃣ Add the built line to the SVG document’s root
        document.RootElement.AppendChild(lineBuilder.Build());

        // 4️⃣ Save the SVG to a file
        document.Save("line_example.svg", new SvgSaveOptions(SvgFileFormat.Svg));
        Console.WriteLine("SVG file created: line_example.svg");
    }
}
