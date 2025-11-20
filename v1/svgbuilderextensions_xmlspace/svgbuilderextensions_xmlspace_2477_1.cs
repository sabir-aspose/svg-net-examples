using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var docBuilder = new SVGDocumentBuilder();

        // Add a <text> element and tell the parser to preserve its white‑space
        docBuilder.AddText(text =>
        {
            // xml:space="preserve"
            text.XmlSpace(XmlSpace.Preserve);

            // The actual text content (white‑space will be kept)
            text.AddContent("   Hello   World   ");
        });

        // Build the SVG document and save it
        var svgDocument = docBuilder.Build();
        svgDocument.Save("preserve-space.svg");
    }
}
