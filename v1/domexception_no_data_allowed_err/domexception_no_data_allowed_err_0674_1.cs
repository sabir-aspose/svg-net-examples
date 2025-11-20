using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM types (DOMException, etc.)

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a <rect> element.
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> node – a shape that does not accept text data.
        var rect = doc.RootElement.GetElementsByTagName("rect")[0];

        try
        {
            // Attempt to assign text data to the <rect> element.
            // This operation is illegal and the DOM will throw a DOMException.
            rect.TextContent = "illegal data";
        }
        catch (DOMException ex) when (ex.Code == DOMException.NO_DATA_ALLOWED_ERR)
        {
            Console.WriteLine("Caught NO_DATA_ALLOWED_ERR: you tried to set data on a node that cannot hold it.");
        }
        catch (DOMException ex)
        {
            // Any other DOM‑related error
            Console.WriteLine($"DOMException (code {ex.Code}): {ex.Message}");
        }
    }
}
