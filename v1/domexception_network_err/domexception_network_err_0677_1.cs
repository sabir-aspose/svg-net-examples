using System;
using Aspose.Svg.Dom;          // DOMException lives here

class Program
{
    static void Main()
    {
        try
        {
            // Simulate a DOM operation that may fail.
            // In real code this could be SvgDocument.Load("http://example.com/image.svg");
            // Here we deliberately throw a DOMException to show the handling pattern.
            throw new DOMException("Network error while fetching external resource");
        }
        catch (DOMException ex)
        {
            // The Code property contains the numeric error code.
            if (ex.Code == DOMException.NETWORK_ERR)
            {
                Console.WriteLine("Caught a network‑related DOMException:");
                Console.WriteLine($"  Name : {ex.Name}");
                Console.WriteLine($"  Message : {ex.Message}");
            }
            else
            {
                Console.WriteLine($"Other DOMException (code {ex.Code}) – {ex.Message}");
            }
        }
    }
}
