using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Load any SVG document (the file itself is not important for the demo)
            var doc = new SvgDocument("sample.svg");

            // Get the root <svg> element
            var root = doc.RootElement;

            // -----------------------------------------------------------------
            // Illegal DOM manipulation that violates the hierarchy rules.
            // For example, trying to append the root element to itself creates
            // a circular parent‑child relationship, which the library rejects.
            // -----------------------------------------------------------------
            root.AppendChild(root);   // <-- this line throws DOMException
        }
        catch (DOMException ex) when (ex.Code == DOMException.HIERARCHY_REQUEST_ERR)
        {
            // The specific hierarchy‑request error has been caught
            Console.WriteLine("Hierarchy request error detected:");
            Console.WriteLine($"Message : {ex.Message}");
            Console.WriteLine($"Code    : {ex.Code}");
            Console.WriteLine($"Name    : {ex.Name}");
        }
        catch (DOMException ex)
        {
            // Any other DOM‑related error
            Console.WriteLine($"Other DOM error (code {ex.Code}): {ex.Message}");
        }
    }
}
