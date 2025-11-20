using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;   // for ColorMatrixOperation enum (referenced by the builder)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the <defs> section.
        var filter = doc.RootElement.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Build an <feColorMatrix> inside the filter.
        //    Here we use the "matrix" type with a simple identity matrix.
        var feColorMatrix = new SVGFEColorMatrixElementBuilder()
            .TypeAndValues(
                ColorMatrixOperation.Matrix,               // operation type
                1, 0, 0, 0,   // first row
                0, 1, 0, 0,   // second row
                0, 0, 1, 0,   // third row
                0, 0, 0, 1,   // fourth row
                0, 0, 0, 0)   // fifth row (offsets)
            .Build();

        // 4. Append the built element to the filter.
        filter.AppendChild(feColorMatrix);

        // 5. Apply the filter to a rectangle (just to have something visible).
        var rect = doc.RootElement.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#myFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG.
        doc.Save("ColorMatrixExample.svg");
    }
}
