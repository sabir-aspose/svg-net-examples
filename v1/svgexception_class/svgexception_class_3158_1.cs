using System;
using Aspose.Svg;               // <-- Aspose.SVG namespace

class Program
{
    static void Main()
    {
        try
        {
            // Imagine a call that may fail, e.g. loading a malformed SVG,
            // applying a transformation matrix, etc.
            // Here we simulate the failure by throwing the exception ourselves.
            throw new SVGException(SVGException.SVG_INVALID_VALUE_ERR);
        }
        catch (SVGException ex)
        {
            Console.WriteLine($"SVG operation failed – code: {ex.Code}");

            if (ex.Code == SVGException.SVG_INVALID_VALUE_ERR)
                Console.WriteLine("Reason: an invalid value was supplied.");
            else if (ex.Code == SVGException.SVG_MATRIX_NOT_IN)
                Console.WriteLine("Reason: the matrix cannot be applied.");
            else
                Console.WriteLine("Reason: unknown SVG error.");
        }
    }
}
