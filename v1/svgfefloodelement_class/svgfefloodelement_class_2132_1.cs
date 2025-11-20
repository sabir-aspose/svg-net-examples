using Aspose.Svg;
using Aspose.Svg.Filters;

public void CreateFloodFilter(string svgPath, string outputPath)
{
    // Load an existing SVG document
    var document = new SVGDocument(svgPath);

    // Create a <feFlood> element (constructor and members are assumed)
    var flood = new SVGFEFloodElement();
    // flood.FloodColor = new SVGColor("red");   // <-- property name to be verified
    // flood.FloodOpacity = 0.5;                // <-- property name to be verified

    // Add the flood element to a <filter> definition
    var filter = new SVGFilterElement();
    filter.AppendChild(flood);
    document.RootElement.AppendChild(filter);

    // Save the modified SVG
    document.Save(outputPath);
}
