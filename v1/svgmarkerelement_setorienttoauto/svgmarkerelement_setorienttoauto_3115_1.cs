using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Dom;           // DOM interfaces (SVGDocument, SVGMarkerElement, etc)

class MarkerOrientDemo
{
    static void Main()
    {
        // 1. Load or create an SVG document
        var doc = new SVGDocument();                 // empty document
        var root = doc.CreateElement("svg");         // <svg> root
        doc.AppendChild(root);

        // 2. Create a <marker> element
        var marker = (SVGMarkerElement)doc.CreateElement("marker");
        root.AppendChild(marker);

        // 3. Set the orient attribute to "auto"
        try
        {
            marker.SetOrientToAuto();                // <-- the API we are demonstrating
            Console.WriteLine("Marker orient set to auto.");
        }
        catch (DOMException ex) when (ex.Code == DOMException.NO_MODIFICATION_ALLOWED_ERR)
        {
            Console.WriteLine("Cannot modify a read‑only attribute: " + ex.Message);
        }

        // (Optional) Save the SVG to see the result
        doc.Save("marker-orient-auto.svg");
    }
}
