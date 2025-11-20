using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class ValidationErrorDemo
{
    static void Main()
    {
        // Load a tiny SVG document (or create a new one)
        var svgDoc = new SvgDocument();
        var root   = svgDoc.RootElement;               // <svg> element

        // Create a <path> element – it cannot have child elements
        var path = svgDoc.CreateElement("path");
        root.AppendChild(path);

        // Create a <rect> element that we will try to insert into <path>
        var rect = svgDoc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");

        try
        {
            // This operation violates partial validity → throws DOMException
            path.InsertBefore(rect, null);
        }
        catch (DOMException ex) when (ex.Code == DOMException.VALIDATION_ERR)
        {
            Console.WriteLine("Validation error caught!");
            Console.WriteLine($"Code   : {ex.Code} (VALIDATION_ERR)");
            Console.WriteLine($"Name   : {ex.Name}");
            Console.WriteLine($"Message: {ex.Message}");
        }
    }
}
