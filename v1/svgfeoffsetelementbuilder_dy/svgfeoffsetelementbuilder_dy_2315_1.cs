using Aspose.Svg;
using Aspose.Svg.Builder;

class FeOffsetExample
{
    static void Main()
    {
        // 1. Load or create an SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .X("-20%")
            .Y("-20%")
            .Width("140%")
            .Height("140%");

        // 3. Create the <feOffset> element
        var offsetBuilder = new SVGFEOffsetElementBuilder()
            .In("SourceGraphic")
            .Result("offsetResult")
            // TODO: set the vertical offset when Dy is available
            // .Dy(10);   // example: shift down by 10 user units
            .Dx(5);      // horizontal offset (example, Dx is known from similar builders)

        // 4. Assemble the filter
        filterBuilder.Add(offsetBuilder);

        // 5. Append the filter to the document's <defs>
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 6. Apply the filter to a shape (e.g., a rectangle)
        var rectBuilder = new SVGRectElementBuilder()
            .X(50).Y(50).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#myFilter)");

        doc.RootElement.AppendChild(rectBuilder.Build());

        // 7. Save the SVG
        doc.Save("feOffsetExample.svg");
    }
}
