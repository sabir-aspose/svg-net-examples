using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a path that the text will follow
        var path = (SVGPathElement)doc.CreateElementNS(SVGNamespace.SVG, "path");
        path.SetAttribute("id", "myPath");
        path.SetAttribute("d", "M 10 80 C 40 10, 65 10, 95 80"); // simple cubic curve
        doc.RootElement.AppendChild(path);

        // 3. Create a <text> element that will hold the <textPath>
        var text = (SVGTextElement)doc.CreateElementNS(SVGNamespace.SVG, "text");
        doc.RootElement.AppendChild(text);

        // 4. Build the <textPath> element with spacing = auto
        var textPathBuilder = new SVGTextPathElementBuilder()
            .Href("#myPath")                                 // reference the path defined above
            .Spacing(TextPathSpacing.Auto)                  // <-- uses the “auto” spacing
            .StartOffset(0);                                 // optional, start at the beginning

        // 5. Append the built <textPath> to the <text> element and add the actual text
        var textPath = (SVGTextPathElement)textPathBuilder.Build(doc);
        textPath.TextContent = "Hello, Aspose.SVG!";
        text.AppendChild(textPath);

        // 6. Save the SVG
        doc.Save("TextPathAutoSpacing.svg");
        Console.WriteLine("SVG saved – open TextPathAutoSpacing.svg to see the result.");
    }
}
