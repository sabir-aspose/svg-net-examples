using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <rect> element.
        //    The builder exposes the rectangle’s properties; here we set only the
        //    corner‑radius (rx) to keep the example short.
        var rectBuilder = new SVGRectElementBuilder();
        rectBuilder.Rx = 5;                 // rounded‑corner radius (confirmed property)

        // 3. Obtain the built element.
        //    The builder’s ToElement() method returns an SVGRectElement instance.
        SVGRectElement rect = rectBuilder.ToElement();

        // 4. Append the rectangle to the document’s root <svg> element.
        doc.Root.AppendChild(rect);

        // 5. Save the SVG file.
        doc.Save("rectangle.svg");
        Console.WriteLine("SVG file created.");
    }
}
