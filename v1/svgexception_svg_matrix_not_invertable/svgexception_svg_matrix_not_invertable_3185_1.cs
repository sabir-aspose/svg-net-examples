using System;
using Aspose.Svg;               // SVGException lives here
using Aspose.Svg.DataTypes;    // SVGMatrix lives here (if you need a matrix)

class Program
{
    static void Main()
    {
        try
        {
            // ---------------------------------------------------------
            // In a real scenario you would call a method that tries to
            // invert an SVGMatrix, e.g.  matrix.Invert();
            // The method would throw SVGException with the code
            // SVGException.SVG_MATRIX_NOT_INVERTABLE if the matrix is
            // singular.  Because the invert method is not shown in the
            // provided docs, we simulate the throw here.
            // ---------------------------------------------------------
            throw new SVGException(SVGException.SVG_MATRIX_NOT_INVERTABLE);
        }
        catch (SVGException ex) when (ex.Code == SVGException.SVG_MATRIX_NOT_INVERTABLE)
        {
            Console.WriteLine("Error: the matrix cannot be inverted.");
        }
        catch (SVGException ex)
        {
            // Handle any other SVGException codes
            Console.WriteLine($"SVGException with code {ex.Code}");
        }
    }
}
