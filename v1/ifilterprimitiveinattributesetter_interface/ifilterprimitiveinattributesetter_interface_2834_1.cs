using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Start building a <filter> element.
        var filterBuilder = doc.RootElement
                               .AddFilter()
                               .SetId("myFilter");

        // 3. Build a Gaussian blur primitive inside the filter.
        //    The builder returned here implements IFilterPrimitiveInAttributeSetter.
        var blurBuilder = filterBuilder
                          .AddGaussianBlur()
                          .SetStdDeviation(4);          // method from IRectAttributeSetter (example)

        // 4. Set the 'in' attribute – this is the part that the interface enables.
        //    The actual method name is not listed in the provided docs, so we show the intent:
        //    ((IFilterPrimitiveInAttributeSetter)blurBuilder).SetIn("SourceGraphic");
        //    (Replace SetIn with the real method when consulting the full API reference.)

        // 5. Finish building and save the SVG.
        doc.Save("filter-example.svg");
    }
}
