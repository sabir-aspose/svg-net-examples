using Aspose.Svg;
using Aspose.Svg.Filters;

class DropShadowDemo
{
    static void Main()
    {
        // Load or create an SVG document
        var doc = new SVGDocument();                     // creates an empty SVG document

        // Create a <filter> element and a <feDropShadow> element
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        var dropShadow = doc.CreateElement("feDropShadow") as SVGFEDropShadowElement;

        // Set the filter id (so it can be referenced later)
        filter.SetAttribute("id", "myShadow");

        // Set the standard deviation – 4px blur horizontally, 2px vertically
        dropShadow.SetStdDeviation(4.0f, 2.0f);

        // Optional: set other required attributes (e.g., offset and color)
        dropShadow.SetAttribute("dx", "2");
        dropShadow.SetAttribute("dy", "2");
        dropShadow.SetAttribute("flood-color", "black");
        dropShadow.SetAttribute("flood-opacity", "0.5");

        // Assemble the filter
        filter.AppendChild(dropShadow);
        doc.RootElement.AppendChild(filter);

        // Apply the filter to a rectangle (example)
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#myShadow)");
        doc.RootElement.AppendChild(rect);

        // Save the SVG
        doc.Save("DropShadow.svg");
    }
}
