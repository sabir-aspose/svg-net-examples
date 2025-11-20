using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // Contains DOMException

class Program
{
    static void Main()
    {
        try
        {
            // Simulate a DOM error – Aspose.SVG throws DOMException for many API calls.
            // Here we create one manually to illustrate the Message property.
            throw new DOMException("The SVG document could not be loaded because the file is missing.");
        }
        catch (DOMException ex)
        {
            // The Message property gives the description we passed to the constructor.
            Console.WriteLine($"DOMException caught:");
            Console.WriteLine($"  Name : {ex.Name ?? "N/A"}");   // may be empty for custom messages
            Console.WriteLine($"  Code : {ex.Code}");
            Console.WriteLine($"  Message : {ex.Message}");
        }
    }
}
