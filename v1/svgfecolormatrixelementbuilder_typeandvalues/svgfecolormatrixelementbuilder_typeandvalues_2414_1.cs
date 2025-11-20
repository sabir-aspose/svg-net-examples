using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document (empty for the demo)
        var doc = new SVGDocument();

        // 2️⃣ Build an <feColorMatrix> that desaturates the image (type = Saturate, value = 0.5)
        var feColorMatrix = new SVGFEColorMatrixElementBuilder()
                                .TypeAndValues(
                                    ColorMatrixOperation.Saturate,   // operation
                                    0.5)                              // single saturation factor
                                .Build();                         // creates the actual element

        // 3️⃣ Create a <filter> element and add the <feColorMatrix> to it
        var filter = new SVGFilterElementBuilder()
                         .AddChild(feColorMatrix)   // add the primitive to the filter
                         .Build();

        // 4️⃣ Append the filter to the document’s <defs> section
        doc.RootElement.AppendChild(filter);

        // 5️⃣ (Optional) Apply the filter to a rectangle so we can see the effect
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(200).Height(100)
                       .Fill("red")
                       .Filter($"url(#{filter.Id})")   // reference the filter by its generated id
                       .Build();

        doc.RootElement.AppendChild(rect);

        // 6️⃣ Save the SVG
        doc.Save("feColorMatrix_example.svg");
    }
}
