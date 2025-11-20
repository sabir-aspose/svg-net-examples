using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new Document();

        // 2. Build an <a> element, set its href and rel attributes,
        //    and add a simple rectangle as the clickable content.
        var aBuilder = new SVGAElementBuilder()
            .Href("https://example.com")          // link destination
            .Rel("noopener noreferrer")           // relationship description
            .SetTarget("_blank");                 // open in a new tab/window

        // 3. Build the <a> element inside the document.
        var aElement = aBuilder.Build(document);

        // 4. Create a rectangle that will be placed inside the <a>.
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("steelblue")
            .Build(document);

        // 5. Append the rectangle to the <a> element.
        aElement.AppendChild(rect);

        // 6. Append the <a> element to the root <svg>.
        document.RootElement.AppendChild(aElement);

        // 7. Save the SVG file.
        document.Save("anchor_with_rel.svg");
    }
}
