using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Enums;   // contains TextPathSpacing

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build the root <svg> element
        var svg = doc.Root()
                     .AddSvg()
                     .Width(200).Height(100);   // optional size

        // 3. Define a path that the text will follow
        var path = svg.AddPath()
                      .Id("myPath")
                      .D("M10 80 Q 95 10 180 80")   // simple quadratic curve
                      .Stroke("black")
                      .Fill("none");

        // 4. Add a <text> element containing a <textPath>
        var textPath = svg.AddText()
                          .AddTextPath()
                          .Href("#myPath")                // reference the path above
                          .Content("Hello Aspose.SVG!")   // the text to render
                          .Spacing(TextPathSpacing.Exact) // <-- set the spacing attribute
                          .Fill("blue")
                          .FontSize(16);

        // 5. Save the SVG file
        doc.Save("TextPathSpacingExample.svg");
        Console.WriteLine("SVG saved.");
    }
}
