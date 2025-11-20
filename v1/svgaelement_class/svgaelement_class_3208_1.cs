using Aspose.Svg;
using Aspose.Svg.Dom;          // for SVGDocument, SVGElement, etc.
using Aspose.Svg.Dom.Svg;      // namespace that usually contains SVG*Element classes

// Example skeleton – replace members with the real ones from the docs
public void CreateLinkElement()
{
    // Load or create an SVG document
    var doc = new SVGDocument();

    // Create an <a> element (SVGAElement) – constructor name is assumed
    var link = doc.CreateElement("a") as SVGAElement;   // cast to the specific type

    // Set the href attribute (property name is assumed)
    link.SetAttribute("href", "https://example.com");

    // Add some child content, e.g., a rectangle
    var rect = doc.CreateElement("rect") as SVGRectElement;
    rect.SetAttribute("width", "100");
    rect.SetAttribute("height", "50");
    rect.SetAttribute("fill", "blue");
    link.AppendChild(rect);

    // Append the link to the root <svg> element
    doc.RootElement.AppendChild(link);

    // Save the SVG
    doc.Save("output.svg");
}
