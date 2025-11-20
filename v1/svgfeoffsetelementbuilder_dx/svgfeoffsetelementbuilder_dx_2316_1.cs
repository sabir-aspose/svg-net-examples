using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a filter element builder
        var filterBuilder = new SVGFilterElementBuilder()
                                .Id("myFilter");          // give the filter an id

        // 2. Create an <feOffset> builder and set the horizontal offset
        var offsetBuilder = new SVGFEOffsetElementBuilder()
                                .Dx(20.0)               // 20 user‑units to the right
                                .Dy(5.0);               // optional vertical offset

        // 3. Add the <feOffset> element to the filter
        filterBuilder.AddChild(offsetBuilder);

        // 4. Build the filter element and attach it to an SVG document
        var document = new SVGDocument();
        document.RootElement.AppendChild(filterBuilder.Build());

        // 5. (Optional) Save the SVG
        document.Save("offset-filter.svg");
    }
}
