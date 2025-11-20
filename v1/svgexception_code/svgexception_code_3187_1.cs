using System;
using Aspose.Svg;          // Namespace that contains SVGException

class Program
{
    static void Main()
    {
        try
        {
            // Simulate an SVG operation that fails.
            // In real code this could be a call such as document.Load("bad.svg");
            // Here we throw the exception manually to demonstrate the Code property.
            throw new SVGException(SVGException.SVG_INVALID_VALUE_ERR);
        }
        catch (SVGException ex)
        {
            Console.WriteLine($"SVG operation failed. Code = {ex.Code}");

            // React to the specific error code
            if (ex.Code == SVGException.SVG_INVALID_VALUE_ERR)
            {
                Console.WriteLine("Reason: an invalid value was supplied to the SVG API.");
            }
            else
            {
                Console.WriteLine("Reason: unknown SVG error.");
            }
        }
    }
}
