using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> that will be referenced later.
        //    (Only the ID is needed for the reference – the actual path data is omitted
        //     for brevity; in a real scenario you would set the "d" attribute as well.)
        var pathBuilder = new SVGPathElementBuilder()
            .Id("myPath");                     // sets id="myPath"
        doc.RootElement().AddChild(pathBuilder); // attach the <path> to the SVG root

        // 3. Build a <textPath> and point it to the path defined above.
        var textPathBuilder = new SVGTextPathElementBuilder()
            .Href("#myPath")                    // sets xlink:href="#myPath"
            .AddTSpan("Hello Aspose.SVG!");     // optional: add the text to render

        // 4. Append the <textPath> (inside a <text> element) to the document.
        var textBuilder = new SVGTextElementBuilder()
            .AddChild(textPathBuilder);         // <text><textPath …>…</textPath></text>
        doc.RootElement().AddChild(textBuilder);

        // 5. Save the SVG file.
        doc.Save("TextPathExample.svg");
    }
}
