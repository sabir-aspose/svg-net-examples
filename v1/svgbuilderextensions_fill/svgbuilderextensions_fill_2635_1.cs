using System.Drawing;               // for Color
using Aspose.Svg;                    // core SVG types
using Aspose.Svg.Builder;            // builder extensions

class Program
{
    static void Main()
    {
        // Create a new SVG document.
        var doc = new SvgDocument();

        // Build a <rect> element and set its fill colour to red.
        // The RectBuilder implements IAttributeSetter / IPresentationAttributeSetter,
        // so the Fill extension is available.
        var rectBuilder = new SVGRectElementBuilder(doc.Root())
            .X(10).Y(20)                // position
            .Width(200).Height(100)     // size
            .Fill(Color.Red);           // <-- set the fill attribute

        // Add the rectangle to the document.
        rectBuilder.Build();

        // Save the SVG file.
        doc.Save("filled-rectangle.svg");
    }
}
