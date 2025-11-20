using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <text> element with the builder.
        var textBuilder = new SVGTextElementBuilder()
            .SetX(50)                     // position on the X‑axis
            .SetY(80)                     // position on the Y‑axis
            .SetFontSize("24px")          // optional styling
            .SetFill("darkblue");         // optional styling

        // 3. Add the actual text content.
        textBuilder.AddText("Hello Aspose.SVG!");

        // 4. Append the built element to the SVG root.
        svgDoc.RootElement.AppendChild(textBuilder.Build());

        // 5. Save the SVG to a file (or stream).
        svgDoc.Save("hello.svg");
        Console.WriteLine("SVG file created: hello.svg");
    }
}
