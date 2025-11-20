using System;
using Aspose.Svg;          // Base namespace
using Aspose.Svg.Dom;      // Contains DOMException

class Program
{
    static void Main()
    {
        try
        {
            // Simulate a DOM operation that fails – e.g. trying to access a missing node.
            // In real code this would be thrown by Aspose.SVG methods; here we create it manually.
            throw new DOMException(
                name: "NotFoundError",                     // error name
                message: "The requested SVG element does not exist."
            );
        }
        catch (DOMException ex)
        {
            Console.WriteLine("DOMException caught:");
            Console.WriteLine($"  Name   : {ex.Name}");
            Console.WriteLine($"  Message: {ex.Message}");
            Console.WriteLine($"  Code   : {ex.Code}");   // 0 because we created it manually

            // If you need to compare with a historic code you can use the constants:
            if (ex.Code == DOMException.NOT_FOUND_ERR)
                Console.WriteLine("  (matches NOT_FOUND_ERR constant)");
        }
    }
}
