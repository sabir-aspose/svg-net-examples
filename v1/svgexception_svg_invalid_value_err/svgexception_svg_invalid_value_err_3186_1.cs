using System;
using Aspose.Svg;          // Aspose.SVG namespace

class Program
{
    static void Main()
    {
        try
        {
            // Simulate an invalid value – here we just throw the exception ourselves.
            // In real code the library would throw this when you pass a bad value
            // to an SVG API (e.g., setting a negative width on an element).
            throw new SVGException(SVGException.SVG_INVALID_VALUE_ERR);
        }
        catch (SVGException ex)
        {
            // The Code property contains the specific error constant.
            if (ex.Code == SVGException.SVG_INVALID_VALUE_ERR)
            {
                Console.WriteLine("Caught an SVGException: invalid value supplied.");
                Console.WriteLine($"Error code: {ex.Code}");
            }
            else
            {
                // Handle other SVGException codes if needed
                Console.WriteLine($"Other SVGException (code {ex.Code})");
            }
        }
    }
}
