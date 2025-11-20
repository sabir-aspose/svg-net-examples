using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document svgDoc = new Document();

        // 2. Build the <title> element.
        var titleBuilder = new SVGTitleElementBuilder()
                              .Attribute("id", "docTitle");   // optional attribute

        // 3. Create the element and attach it to the document.
        SVGTitleElement titleElement = titleBuilder.BuildElement(svgDoc);

        // 4. Set the textual content of the title.
        //    (ITextContentSetter is implemented by the builder, so we can use the
        //     TextContent property that the underlying SVGTitleElement exposes.)
        titleElement.TextContent = "My Sample SVG";

        // 5. Append the title to the root <svg> element.
        svgDoc.RootElement.AppendChild(titleElement);

        // 6. Save the SVG file (optional, just to see the result).
        svgDoc.Save("sample.svg");
    }
}
