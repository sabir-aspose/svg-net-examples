using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM‑related types (DOMException, etc.)

class Program
{
    static void Main()
    {
        try
        {
            // Attempt an operation that will cause a type‑conversion error.
            // For demonstration we deliberately call a non‑existent method
            // that the library would normally throw a TYPE_ERR for.
            // (Replace with a real API call that can produce TYPE_ERR.)
            throw new DOMException("TypeError", "Cannot convert expression to the required type");
        }
        catch (DOMException ex) when (ex.Code == DOMException.TYPE_ERR)
        {
            Console.WriteLine($"Caught a TYPE_ERR (code {ex.Code}): {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Handle any other DOMException
            Console.WriteLine($"Other DOMException (code {ex.Code}): {ex.Message}");
        }
    }
}
