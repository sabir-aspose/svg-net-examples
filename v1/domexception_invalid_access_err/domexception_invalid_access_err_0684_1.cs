using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document.
        var svgDoc = new SVGDocument();
        svgDoc.LoadSvg("<svg width='100' height='100'><rect id='r1' width='50' height='50'/></svg>");

        // 2. Get the <rect> element.
        var rect = (SvgRectElement)svgDoc.GetElementById("r1");

        try
        {
            // 3. Attempt an unsupported operation:
            //    The 'id' attribute of an element is read‑only in the DOM implementation,
            //    so setting it throws INVALID_ACCESS_ERR.
            rect.SetAttribute("id", "newId");
        }
        catch (DOMException ex)
        {
            // 4. Check the error code.
            if (ex.Code == DOMException.INVALID_ACCESS_ERR)
            {
                Console.WriteLine("Caught INVALID_ACCESS_ERR:");
                Console.WriteLine($"  Name   : {ex.Name}");
                Console.WriteLine($"  Message: {ex.Message}");
            }
            else
            {
                Console.WriteLine($"Other DOMException (code {ex.Code}) – {ex.Message}");
            }
        }
    }
}
