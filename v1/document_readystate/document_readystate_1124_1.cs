using System;
using Aspose.Svg;          // SVGDocument class
using Aspose.Svg.Dom;      // Document and ReadyState

class Program
{
    static void Main()
    {
        // Load an SVG file synchronously – the constructor blocks until loading finishes.
        var svgPath = "sample.svg";
        using (SVGDocument doc = new SVGDocument(svgPath))
        {
            // After the constructor returns the document is already "complete".
            Console.WriteLine($"ReadyState : {doc.ReadyState}");

            // You can also read the document URI if needed.
            Console.WriteLine($"DocumentURI: {doc.DocumentURI}");
        }
    }
}
