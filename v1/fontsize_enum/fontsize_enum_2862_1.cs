using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an SVG document builder.
        var svgBuilder = new SvgDocumentBuilder();

        // 2. Add a <text> element at position (20,40).
        //    The builder API (as of the current docs) provides a TextBuilder
        //    that accepts the text content and lets you configure its style.
        var text = svgBuilder
            .AddText("Hello, Aspose.SVG!", 20, 40)   // content + coordinates
            .SetFontFamily("Arial")                 // optional: set a font family
            .SetFontSize(FontSize.Medium)           // <-- use the FontSize enum
            .SetFillColor("#000000");               // optional: black fill

        // 3. Save the SVG to a file.
        svgBuilder.Save("sample.svg");
        Console.WriteLine("SVG file created: sample.svg");
    }
}
