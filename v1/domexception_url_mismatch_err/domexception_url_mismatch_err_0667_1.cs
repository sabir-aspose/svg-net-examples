using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Attempt to load an SVG that contains a <use> element whose href
            // points to a different document.  The library will throw a
            // DOMException with the URL_MISMATCH_ERR code.
            var doc = new SvgDocument();
            doc.Load("mismatched-url.svg");   // <-- replace with your file
        }
        catch (DOMException ex) when (ex.Code == DOMException.URL_MISMATCH_ERR)
        {
            Console.WriteLine("Caught a URL mismatch error:");
            Console.WriteLine($"  Code   : {ex.Code}");
            Console.WriteLine($"  Name   : {ex.Name}");
            Console.WriteLine($"  Message: {ex.Message}");
            // Your recovery logic here (e.g., fix the href, log, etc.)
        }
        catch (DOMException ex)
        {
            // Handle other DOMException types
            Console.WriteLine($"Other DOMException – Code:{ex.Code}, Name:{ex.Name}");
        }
        catch (Exception ex)
        {
            // Handle non‑DOM exceptions
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
