using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class MorphologyDemo
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document.
        var doc = new SVGDocument();

        // 2️⃣ Define a filter that dilates the image by a radius of 4px.
        var filter = new SVGFilterElementBuilder()
            .Id("dilateFilter")
            .AddChild(
                new SVGFEMorphologyElementBuilder()
                    .Operator(MorphologyOperator.Dilate)   // ← sets Operator
                    .RadiusX(4)                            // ← horizontal radius
                    .RadiusY(4)                            // ← vertical radius
                    .In1("SourceGraphic")                  // input image
                    .Result("dilated")                     // name for later use
            )
            .Build();

        // 3️⃣ Add the filter to the <defs> section.
        doc.RootElement.AppendChild(filter);

        // 4️⃣ Create a rectangle that uses the filter.
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(180).Height(80)
            .Fill("orange")
            .Filter("url(#dilateFilter)")   // apply the morphology filter
            .Build();

        doc.RootElement.AppendChild(rect);

        // 5️⃣ Save the SVG.
        doc.Save("MorphologyExample.svg");
    }
}
