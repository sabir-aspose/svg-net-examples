using System;
using Aspose.Svg;               // Root namespace
using Aspose.Svg.Dom;           // Contains DOMException

class Program
{
    static void Main()
    {
        try
        {
            // Simulate an unsupported operation – e.g. trying to set an
            // attribute that the SVG implementation does not support.
            // Here we just throw the exception manually to show the pattern.
            throw new DOMException(
                "NotSupportedError",                     // name (optional)
                "The requested operation is not supported.");
        }
        catch (DOMException ex) when (ex.Code == DOMException.NOT_SUPPORTED_ERR)
        {
            Console.WriteLine($"Caught NOT_SUPPORTED_ERR (code {ex.Code}): {ex.Message}");
        }
        catch (DOMException ex)
        {
            // Other DOMException codes could be handled here
            Console.WriteLine($"DOMException (code {ex.Code}): {ex.Message}");
        }
    }
}
