using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder types
using Aspose.Svg.Builder.Extensions; // brings the Height extension into scope

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var docBuilder = new SvgDocumentBuilder();

        // Build a <rect> element and set its height to 80 px
        var rectBuilder = docBuilder
            .Root()                     // start building the <svg> root
            .Rect()                     // create a <rect> builder
            .Width(120)                 // (width is set similarly)
            .Height(80)                 // <-- Height extension in action
            .X(10)                      // position X
            .Y(20)                      // position Y
            .Fill("steelblue");         // fill colour

        // Finish the document and save it
        var document = docBuilder.Build();
        document.Save("output.svg");
    }
}
