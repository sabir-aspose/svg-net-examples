using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.DataTypes;   // SVGMatrix implements IMatrix

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SVGDocument("input.svg");

        // Create a renderer and obtain its GraphicContext
        var renderer = new SvgRenderer();
        var gc = renderer.GraphicContext;

        // Build a translation matrix: move everything 80px right, 40px down
        IMatrix translate = new SVGMatrix().Translate(80f, 40f);

        // Apply the matrix to the GraphicContext
        gc.TransformationMatrix = translate;

        // Render the transformed SVG to a PNG file
        renderer.Render(doc, "output.png");

        Console.WriteLine("Rendered with translation matrix applied.");
    }
}
