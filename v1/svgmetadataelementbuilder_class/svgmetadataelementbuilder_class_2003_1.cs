using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <metadata> element
        var metaBuilder = new SVGMetadataElementBuilder()
            .Attribute("id", "docMeta")               // any attribute you need
            .Attribute("xml:space", "preserve");      // example attribute

        // 3. Create the element and add some text content
        SVGMetadataElement meta = metaBuilder.Build(doc);
        meta.TextContent = "Created with Aspose.SVG – author: John Doe";

        // 4. Attach the metadata element to the root <svg>
        doc.RootElement.AppendChild(meta);

        // 5. Save the SVG file
        doc.Save("output.svg");
    }
}
