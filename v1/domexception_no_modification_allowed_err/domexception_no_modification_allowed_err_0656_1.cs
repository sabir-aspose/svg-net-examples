using System;
using Aspose.Svg.Dom;          // DOM classes (DOMException, etc.)

class Program
{
    static void Main()
    {
        try
        {
            // Simulate an illegal modification.
            // In real code this would be a call such as node.SetAttribute(...)
            // on a read‑only node, which the library would throw for.
            throw new DOMException(
                name: "NO_MODIFICATION_ALLOWED_ERR",
                message: "Attempt to modify a read‑only SVG element.");
        }
        catch (DOMException ex)
        {
            // The Code property contains the specific error constant.
            if (ex.Code == DOMException.NO_MODIFICATION_ALLOWED_ERR)
            {
                Console.WriteLine("Caught NO_MODIFICATION_ALLOWED_ERR:");
                Console.WriteLine($"Message: {ex.Message}");
            }
            else
            {
                // Other DOMException types
                Console.WriteLine($"Other DOMException (code {ex.Code}): {ex.Message}");
            }
        }
    }
}
