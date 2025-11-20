using Aspose.Svg;
using Aspose.Svg.Builder;          // for the builders
using Aspose.Svg.Filters;          // for SVGFEColorMatrixElement & constants

class HueRotateDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a rectangle that we will colour‑shift
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "120");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "red");
        doc.RootElement.AppendChild(rect);

        // 3. Build the <feColorMatrix> element – type = hueRotate, value = 60°
        var feColorMatrix = new SVGFEColorMatrixElementBuilder()
            .TypeAndValues(
                ColorMatrixOperation.HueRotate,   // enum value maps to the constant above
                60.0                               // degrees of hue rotation
            );

        // 4. Create a <filter> element and place the feColorMatrix inside it
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "hueFilter");
        filter.AppendChild(feColorMatrix.Build());   // Build() returns the configured element

        // 5. Reference the filter from the rectangle
        rect.SetAttribute("filter", "url(#hueFilter)");

        // 6. Add the filter definition to the SVG and save
        doc.RootElement.AppendChild(filter);
        doc.Save("HueRotateExample.svg");
    }
}
