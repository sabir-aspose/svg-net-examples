using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <title> element with some text and an optional attribute
        var titleBuilder = new SVGTitleElementBuilder()
                               .Attribute("id", "docTitle");   // any attribute you need

        // The builder creates the element and adds the supplied text content.
        // Here we use BuildElement so we can set the inner text ourselves.
        var titleElement = titleBuilder.BuildElement(doc);
        titleElement.TextContent = "Sample SVG created with Aspose.SVG";

        // 3. Append the title to the root <svg> element
        doc.RootElement.AppendChild(titleElement);

        // 4. Save the SVG file
        doc.Save("sample.svg");
        Console.WriteLine("SVG with title saved.");
    }
}
