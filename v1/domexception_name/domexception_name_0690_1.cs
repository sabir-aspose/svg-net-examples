using System;
using Aspose.Svg;               // core namespace
using Aspose.Svg.Dom;           // DOM classes, including DOMException

class Program
{
    static void Main()
    {
        try
        {
            // Force a DOMException – use the constructor that takes a name and a message
            throw new DOMException("NAMESPACE_ERR", "Invalid namespace used while creating an element.");
        }
        catch (DOMException ex)
        {
            // The Name property tells us which error occurred
            Console.WriteLine($"DOMException caught:");
            Console.WriteLine($"  Name   : {ex.Name}");
            Console.WriteLine($"  Code   : {ex.Code}");   // optional, shows the historic numeric code
            Console.WriteLine($"  Message: {ex.Message}");
        }
    }
}
