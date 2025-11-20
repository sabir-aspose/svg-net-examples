using System;
using Aspose.Svg;          // Namespace that contains SVGException

class Program
{
    static void Main()
    {
        try
        {
            // Simulate an SVG operation that fails.
            // In real code this could be: svgDocument.RootElement.SetAttribute("width", "-10");
            // Here we throw the exception manually to show handling.
            throw new SVGException(SVGException.SVG_INVALID_VALUE_ERR);
        }
        catch (SVGException ex)
        {
            Console.WriteLine($"SVG operation failed. Code = {ex.Code}");

            if (ex.Code == SVGException.SVG_INVALID_VALUE_ERR)
                Console.WriteLine("Reason: an invalid value was supplied.");
            else if (ex.Code == SVGException.SVG_WRONG_TYPE_ERR)
                Console.WriteLine("Reason: wrong object type.");
            else
                Console.WriteLine("Reason: unknown SVG error.");
        }
    }
}
