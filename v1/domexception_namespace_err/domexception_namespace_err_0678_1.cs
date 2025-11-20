using System;
using Aspose.Svg.Dom;          // DOM classes, including DOMException

class NamespaceErrorDemo
{
    static void Main()
    {
        try
        {
            // ----- code that may violate a namespace rule -----
            // (In a real scenario this could be Document.CreateElementNS,
            //  setting an attribute with a wrong namespace, etc.)
            // For the demo we throw the exception ourselves.
            throw new DOMException("NAMESPACE_ERR",
                                   "Attempted to use an invalid XML namespace.");
        }
        catch (DOMException ex)
        {
            // The library sets the Code property to the appropriate constant.
            // Here we compare it with the predefined NAMESPACE_ERR value.
            if (ex.Code == DOMException.NAMESPACE_ERR)
            {
                Console.WriteLine("Caught a namespace error:");
                Console.WriteLine($"  Name   : {ex.Name}");
                Console.WriteLine($"  Message: {ex.Message}");
                Console.WriteLine($"  Code   : {ex.Code} (NAMESPACE_ERR)");
            }
            else
            {
                // Other DOM‑related errors
                Console.WriteLine($"Other DOMException: {ex.Message}");
            }
        }
    }
}
