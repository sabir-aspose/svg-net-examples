using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the file must exist on disk)
        var doc = new SvgDocument("sample.svg");

        // 2. Find the first <rect> element in the document
        //    QuerySelector is part of the DOM API that is confirmed in the context.
        var rect = doc.QuerySelector("rect") as Element;
        if (rect == null)
        {
            Console.WriteLine("No <rect> element found.");
            return;
        }

        // 3. The rectangle has an attribute like:  svg:fill="green"
        //    Remove that attribute using its namespace URI and local name.
        const string svgNs = "http://www.w3.org/2000/svg";
        rect.RemoveAttributeNS(svgNs, "fill");

        // 4. Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
        Console.WriteLine("Attribute removed and file saved.");
    }
}
