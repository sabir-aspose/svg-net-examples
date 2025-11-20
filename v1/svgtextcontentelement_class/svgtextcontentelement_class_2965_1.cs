using Aspose.Svg;
using Aspose.Svg.Dom;

// Load an SVG document
using (var document = new SVGDocument("input.svg"))
{
    // Find the first <text> element (inherits from SVGTextContentElement)
    var textElement = document.RootElement.GetElementsByTagName("text")[0] as SVGTextContentElement;

    // Example operations (replace with actual members from the docs)
    // string current = textElement.TextContent;
    // textElement.TextContent = "New text";

    // Save the modified SVG
    document.Save("output.svg");
}
