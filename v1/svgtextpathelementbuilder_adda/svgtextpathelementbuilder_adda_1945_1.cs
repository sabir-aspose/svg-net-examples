using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var document = new SVGDocument();

        // 2. Get the root <svg> element (created automatically)
        SVGSVGElement root = document.RootElement;

        // 3. Create a <path> that the <textPath> will reference
        var pathBuilder = new SVGPathElementBuilder()
                             .SetAttribute("id", "myPath")
                             .SetAttribute("d", "M10,80 C40,10 65,10 95,80");
        root.AppendChild(pathBuilder.Build());

        // 4. Build a <textPath> element
        var textPathBuilder = new SVGTextPathElementBuilder()
                                 // Example of a generic attribute setter (if available)
                                 // .SetAttribute("href", "#myPath")
                                 // .SetAttribute("startOffset", "50%");
                                 .SetTextContent("Hello, Aspose.SVG!");

        // 5. Append the <textPath> to a <text> element (required by SVG spec)
        var textBuilder = new SVGTextElementBuilder()
                              .AppendChild(textPathBuilder.Build());

        root.AppendChild(textBuilder.Build());

        // 6. Save the SVG to a file
        document.Save("TextPathExample.svg");
        Console.WriteLine("SVG file created: TextPathExample.svg");
    }
}
