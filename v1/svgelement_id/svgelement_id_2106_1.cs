using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Dom;             // DOM interfaces
using Aspose.Svg.Dom.Svg;         // Specific SVG element classes

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var document = new SVGDocument("sample.svg");

        // Find the first <rect> element in the document
        var rect = (SVGRectElement)document.GetElementsByTagName("rect")[0];

        // 1️⃣ Read the current id (empty string if not present)
        Console.WriteLine($"Original id: '{rect.Id}'");

        // 2️⃣ Assign a new id
        try
        {
            rect.Id = "my-unique-rect";
            Console.WriteLine($"New id set to: '{rect.Id}'");
        }
        catch (DOMException ex) when (ex.Code == DOMException.NO_MODIFICATION_ALLOWED_ERR)
        {
            Console.WriteLine("Cannot modify the id – the attribute is read‑only.");
        }

        // Save the modified SVG
        document.Save("sample_modified.svg");
    }
}
