using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a rectangle builder
        var rectBuilder = new SVGRectElementBuilder();

        // 3. Set the rectangle’s attributes (the Attribute method is inherited
        //    from SVGElementBuilder<T>). You can also use the strongly‑typed
        //    helpers such as X(), Y(), Width(), Height() if they are available
        //    in your version of the library.
        rectBuilder
            .Attribute("x", "20")          // left‑top corner X
            .Attribute("y", "30")          // left‑top corner Y
            .Attribute("width", "150")     // rectangle width
            .Attribute("height", "100")    // rectangle height
            .Attribute("fill", "orange");  // fill colour

        // 4. Build the <rect> element and add it to the document’s root <svg>
        var rectElement = rectBuilder.Build(doc);
        doc.RootElement.AppendChild(rectElement);

        // 5. Save the SVG file
        doc.Save("rectangle.svg");
        Console.WriteLine("SVG file 'rectangle.svg' created.");
    }
}
