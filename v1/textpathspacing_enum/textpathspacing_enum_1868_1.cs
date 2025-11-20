using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Define a simple circular path that the text will follow.
        var path = new SvgPathElement("M 150 150 m -100, 0 a 100,100 0 1,0 200,0 a 100,100 0 1,0 -200,0");
        doc.Root.AppendChild(path);

        // 3. Build a <textPath> element and set the spacing strategy.
        var textPathBuilder = new TextPathBuilder()
            .SetPathReference(path)                     // associate with the path defined above
            .SetText("Aspose.SVG – exact spacing")      // the text to render
            .SetSpacing(TextPathSpacing.Exact);         // <-- use the enum here

        // 4. Add the built element to the document.
        doc.Root.AppendChild(textPathBuilder.Build());

        // 5. Save the SVG file.
        doc.Save("TextPathSpacing_Exact.svg");
    }
}
