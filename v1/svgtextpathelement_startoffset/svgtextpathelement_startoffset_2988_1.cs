using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple path that will be used by the textPath
        var pathBuilder = new SVGPathElementBuilder()
            .D("M 10 80 C 40 10, 65 10, 95 80")   // cubic‑bezier curve
            .Stroke("black")
            .Fill("none");
        doc.RootElement.AppendChild(pathBuilder.Build());

        // 3. Create a <text> element that contains a <textPath>
        var textPathBuilder = new SVGTextPathElementBuilder()
            .Href("#path1")               // reference the path by its id (set below)
            .StartOffset(30, LengthType.Px) // ← shift text 30 px from the start of the path
            .TextContent("Hello Aspose.SVG!");

        // 4. Wrap the textPath in a <text> element
        var textBuilder = new SVGTextElementBuilder()
            .AppendChild(textPathBuilder);

        // 5. Add the <text> element to the document
        doc.RootElement.AppendChild(textBuilder.Build());

        // 6. Save the SVG file
        doc.Save("TextPathWithStartOffset.svg");
    }
}
