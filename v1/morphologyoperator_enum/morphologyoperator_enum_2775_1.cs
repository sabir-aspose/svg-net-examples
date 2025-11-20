using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains MorphologyOperator and filter builders

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // Build a morphology filter that *dilates* the graphic by a radius of 3
        var morphologyFilter = new FilterBuilder()
            .Morphology()
                .SetOperator(MorphologyOperator.Dilate)   // ← use the enum here
                .SetRadiusX(3)                            // horizontal radius
                .SetRadiusY(3)                            // vertical radius
                .Build();                                 // creates the filter element

        // Attach the filter to the root <svg> element (or any specific element)
        doc.RootElement.SetAttribute("filter", $"url(#{morphologyFilter.Id})");

        // Save the result
        doc.Save("output.svg");
    }
}
