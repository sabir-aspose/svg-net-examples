using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Load an SVG document (any simple file will do)
            var doc = new SVGDocument("sample.svg");

            // Attempt an operation that may exceed the DOMString size.
            // For illustration we call a method that can throw DOMException.
            // (Replace with a real call that sets a huge text value if needed.)
            doc.RootElement.SetAttribute("id", new string('x', 1_000_000));
        }
        catch (DOMException ex)   // catches only DOM‑related errors
        {
            if (ex.Code == DOMException.DOMSTRING_SIZE_ERR)
            {
                Console.WriteLine("Caught DOMSTRING_SIZE_ERR:");
                Console.WriteLine($"  Name    : {ex.Name}");
                Console.WriteLine($"  Message : {ex.Message}");
            }
            else
            {
                // other DOM errors
                Console.WriteLine($"Other DOMException (code {ex.Code}): {ex.Message}");
            }
        }
    }
}
