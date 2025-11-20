using System;
using Aspose.Svg;          // <-- required namespace

class Program
{
    static void Main()
    {
        try
        {
            // Simulate a call that would pass a wrong‑type object.
            // In real code this could be something like:
            //   svgDocument.RootElement.AppendChild(someNonSvgNode);
            // Here we throw the exception manually to demonstrate handling.
            throw new SVGException(SVGException.SVG_WRONG_TYPE_ERR);
        }
        catch (SVGException ex) when (ex.Code == SVGException.SVG_WRONG_TYPE_ERR)
        {
            Console.WriteLine("Caught SVGException: wrong type was supplied.");
            Console.WriteLine($"Error code: {ex.Code}");
        }
        catch (SVGException ex)
        {
            // Handle other SVG‑related errors
            Console.WriteLine($"Other SVGException (code {ex.Code})");
        }
    }
}
