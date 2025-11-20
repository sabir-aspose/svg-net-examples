using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;          // for ShapeRendering enum

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var docBuilder = new SvgDocumentBuilder();

        // Add a rectangle and set its shape‑rendering attribute
        docBuilder
            .AddRectangle()
                .X(10).Y(10).Width(180).Height(80)
                .Fill("orange")
                .Stroke("black")
                .StrokeWidth(2)
                // <-- set the shape‑rendering attribute
                .ShapeRendering(ShapeRendering.GeometricPrecision)
            .End();   // finish the rectangle element

        // Save the SVG to a file
        docBuilder.Save("rectangle_with_shape_rendering.svg");
    }
}
