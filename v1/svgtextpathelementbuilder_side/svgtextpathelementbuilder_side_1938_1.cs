using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Add a simple circular path that will be used by the textPath
        var pathBuilder = new SVGPathElementBuilder()
            .Path("M 100,150 a 50,50 0 1,1 0,-0.1")   // a tiny arc – just a closed circle
            .Id("myPath");                           // give the path an id

        doc.Root.AppendChild(pathBuilder.Build());

        // 3. Build a <textPath> that follows the circle
        var textPathBuilder = new SVGTextPathElementBuilder()
            .Side(HorizontalEdge.Right)               // ← place text on the right side of the path
            .StartOffset(0)                           // start at the beginning of the path
            .AddTSpan(t => t
                .Text("Hello Aspose.SVG!")            // the actual text
                .FontSize(16));

        // 4. Wrap the <textPath> inside a <text> element (required by SVG)
        var textBuilder = new SVGTextElementBuilder()
            .AddTextPath(_ => textPathBuilder);

        doc.Root.AppendChild(textBuilder.Build());

        // 5. Save the SVG file
        doc.Save("TextOnPath.svg");
        Console.WriteLine("SVG file created.");
    }
}
