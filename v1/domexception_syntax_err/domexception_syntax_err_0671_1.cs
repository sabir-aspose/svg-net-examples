using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // DOM classes, including DOMException

class Program
{
    static void Main()
    {
        try
        {
            // In a real scenario the library would throw this for an illegal string.
            // Here we throw it manually to demonstrate the use of SYNTAX_ERR.
            throw new DOMException(
                name: "SyntaxError",                     // matches the SYNTAX_ERR name
                message: "Invalid color value 'bluered'.");
        }
        catch (DOMException ex)
        {
            // Check whether the exception corresponds to a syntax error.
            if (ex.Code == DOMException.SYNTAX_ERR)
            {
                Console.WriteLine($"Caught SYNTAX_ERR: {ex.Message}");
            }
            else
            {
                Console.WriteLine($"Other DOMException ({ex.Name}): {ex.Message}");
            }
        }
    }
}
