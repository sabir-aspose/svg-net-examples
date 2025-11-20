using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.DataTypes;   // SVGMatrix implements IMatrix

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG you have)
        var doc = new SVGDocument("sample.svg");

        // Assume the first path element uses a texture brush.
        // (In real code you would obtain the brush from the element’s Fill.)
        ITransformableBrush brush = doc.RootElement
                                         .GetElementsByTagName("path")[0]
                                         .Fill as ITransformableBrush;

        if (brush == null)
        {
            Console.WriteLine("No transformable brush found.");
            return;
        }

        // Create an identity matrix and translate the brush 40 units right.
        IMatrix matrix = new SVGMatrix();               // identity matrix
        matrix = ((SVGMatrix)matrix).Translate(40, 0);  // apply translation

        // Apply the matrix to the brush
        brush.TransformationMatrix = matrix;

        // Show the resulting matrix (for demonstration)
        Console.WriteLine(((SVGMatrix)brush.TransformationMatrix).ToString());

        // Save the modified SVG
        doc.Save("sample_transformed.svg");
    }
}
