using System;
using Aspose.Svg;                 // Aspose.Svg namespace
using Aspose.Svg.Dom;            // DOM types, including DOMException

class Program
{
    static void Main()
    {
        try
        {
            // -------------------------------------------------
            // Simulate a call that receives an invalid expression.
            // In real code this could be a call like:
            //   document.QuerySelector("??invalid??");
            // -------------------------------------------------
            throw new DOMException(
                name: "InvalidExpressionError",
                message: "The supplied expression is not a valid CSS selector.");
        }
        catch (DOMException ex) when (ex.Code == DOMException.INVALID_EXPRESSION_ERR)
        {
            // This block runs only for INVALID_EXPRESSION_ERR
            Console.WriteLine($"Caught INVALID_EXPRESSION_ERR:");
            Console.WriteLine($"  Name   : {ex.Name}");
            Console.WriteLine($"  Message: {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Any other DOMException
            Console.WriteLine($"Other DOMException – Code:{ex.Code}, Name:{ex.Name}");
        }
    }
}
