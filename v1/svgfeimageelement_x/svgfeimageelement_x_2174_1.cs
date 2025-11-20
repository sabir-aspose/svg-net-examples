using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an existing SVG document
        var doc = new SVGDocument("input.svg");

        // Create a new feImage filter element
        var feImage = new SVGFEImageElement(doc);

        // Example: set the X coordinate (if X is an SVGAnimatedLength)
        // feImage.X.BaseVal = new SVGLength(10, SVGLengthUnitType.Number);
        // If X is a simple float or double:
        // feImage.X = 10.0;

        // Append the filter element to a filter definition
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(feImage);
        doc.RootElement.AppendChild(filter);

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
