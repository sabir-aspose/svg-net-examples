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

        // 2. Build a <metadata> element
        var metaBuilder = new SVGMetadataElementBuilder();

        // Set a custom attribute (e.g., an id)
        metaBuilder.Attribute("id", "myMetadata");

        // Add simple text content – the ITextContentSetter interface
        // provides the SetText method (inferred from the interface name)
        // If the concrete method name differs, replace it with the one
        // offered by the library version you use.
        metaBuilder.SetText("Created with Aspose.SVG – author: John Doe");

        // 3. Obtain the built element
        SVGMetadataElement metadataElement = metaBuilder.Build();

        // 4. Append the metadata element to the root <svg> element
        document.Root.AppendChild(metadataElement);

        // 5. Save the SVG file
        document.Save("output.svg");
    }
}
