using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load a simple SVG (could be any existing file)
        var doc = new SVGDocument("input.svg");

        // Create a filter definition
        var filter = new SVGFilterElementBuilder()
                         .Id("dilateFilter")
                         .Build();

        // Build an feMorphology element that dilates with a radius of 4px
        var morphology = new SVGFEMorphologyElementBuilder()
                             .Operator(MorphologyOperator.Dilate)   // <-- uses the enum (value 1)
                             .Radius(4)                             // radiusX = radiusY = 4
                             .Build();

        // Add the primitive to the filter
        filter.AppendChild(morphology);

        // Attach the filter to a target element (e.g., a rectangle)
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(100).Height(50)
                       .Fill("orange")
                       .Filter("url(#dilateFilter)")
                       .Build();

        // Build the SVG root and add filter + shape
        var root = new SVGSVGElementBuilder()
                       .Width(200).Height(100)
                       .AppendChild(filter)
                       .AppendChild(rect)
                       .Build();

        doc.RootElement = root;

        // Save the result
        doc.Save("output.svg");
    }
}
