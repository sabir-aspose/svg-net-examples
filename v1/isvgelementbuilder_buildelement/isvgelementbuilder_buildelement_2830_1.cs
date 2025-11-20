using System;
using Aspose.Svg;                     // Core SVG classes (Document, SVGElement, …)
using Aspose.Svg.Builder;            // Builder interfaces and base classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document – this provides the context for the element.
        var doc = new Document();

        // 2. Create a builder for a <rect> element.
        //    SVGElementBuilder<T> implements ISVGElementBuilder.
        var rectBuilder = new SVGElementBuilder<Aspose.Svg.SVGRectElement>();

        // 3. Add a few attributes (width, height, fill, etc.).
        rectBuilder
            .Attribute("x", "10")
            .Attribute("y", "20")
            .Attribute("width", "150")
            .Attribute("height", "80")
            .Attribute("fill", "orange")
            .Attribute("stroke", "black");

        // 4. Build the element and attach it to the document.
        SVGElement rect = rectBuilder.BuildElement(doc);

        // 5. Append the rectangle to the root <svg> element.
        doc.RootElement.AppendChild(rect);

        // 6. Save the result (optional – just to prove it works).
        doc.Save("output.svg");
        Console.WriteLine("SVG file created.");
    }
}
