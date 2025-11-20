using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the element builders
using Aspose.Svg.Dom;              // SVG document model

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Obtain a builder for a <rect> element.
        //    RectElementBuilder implements ICompositeAttributeSetter,
        //    which in turn includes ICoreAttributeSetter.
        IRectElementBuilder rectBuilder = new RectElementBuilder();

        // 3. Set core attributes (exposed by ICoreAttributeSetter).
        rectBuilder.Id = "myRect";               // core attribute: id
        rectBuilder.XmlBase = "http://example/"; // core attribute: xml:base

        // 4. Set shape‑specific attributes (provided by IShapeAttributeSetter).
        rectBuilder.X = 10;
        rectBuilder.Y = 20;
        rectBuilder.Width = 200;
        rectBuilder.Height = 100;
        rectBuilder.Fill = "orange";

        // 5. Build the element and add it to the document.
        SvgElement rect = rectBuilder.Build();
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG file (optional – just to see the result).
        doc.Save("output.svg");
        Console.WriteLine("SVG file created with core attributes set.");
    }
}
