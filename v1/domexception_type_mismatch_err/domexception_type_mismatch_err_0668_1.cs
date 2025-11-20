using System;
using Aspose.Svg.Dom;          // DOMException lives here

class Program
{
    static void Main()
    {
        try
        {
            // Simulate an operation that supplies a wrong‑type value.
            // In real code this would be a call to an Aspose.SVG API that
            // validates the argument and throws a DOMException with the
            // TYPE_MISMATCH_ERR code.
            throw new DOMException(
                name: "TYPE_MISMATCH_ERR",
                message: "A string was supplied where a numeric value was expected.");
        }
        catch (DOMException ex) when (ex.Code == DOMException.TYPE_MISMATCH_ERR)
        {
            // This block runs only for type‑mismatch errors.
            Console.WriteLine($"Caught TYPE_MISMATCH_ERR: {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Other DOMException types can be handled here.
            Console.WriteLine($"Other DOMException (code {ex.Code}): {ex.Message}");
        }
    }
}
