using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // Create a <filter> element that will hold the feColorMatrix
        var filter = new SVGFilterElement(doc);
        filter.Id = "saturateFilter";

        // Build the <feColorMatrix> primitive:
        //   type = "saturate", values = 0.5 (reduce saturation to 50%)
        var feColorMatrix = new SVGFEColorMatrixElementBuilder()
            .TypeAndValues(ColorMatrixOperation.Saturate, 0.5)
            .Result("saturated")   // optional – name of the output of this primitive
            .Build(filter);

        // Append the primitive to the filter element
        filter.AppendChild(feColorMatrix);

        // Add the filter to the SVG document's <defs> section
        doc.RootElement.AppendChild(filter);

        // Apply the filter to a target element (e.g., the first <rect>)
        var target = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;
        target?.SetAttribute("filter", "url(#saturateFilter)");

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
