using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document via the builder.
        var svgBuilder = new SVGBuilder()
            .AddSvg(svg =>                     // <svg …>
            {
                svg.Width(200).Height(200);

                // <defs> containing a filter with an feOffset.
                svg.AddDefs(defs => defs
                    .AddFilter(filter => filter
                        .Id("myOffsetFilter") // <filter id="myOffsetFilter">
                        .AddFeOffset(offset =>   // <feOffset …>
                        {
                            offset.Dx(15);      // shift 15 units on X
                            offset.Dy(10);      // shift 10 units on Y
                            offset.In("SourceGraphic");
                            offset.Result("offsetResult");
                        })));

                // A rectangle that uses the filter we just defined.
                svg.AddRect(rect => rect
                    .X(20).Y(20).Width(160).Height(160)
                    .Fill("orange")
                    .Filter("url(#myOffsetFilter)"));
            });

        // Build the SVG document and save it.
        SVGDocument doc = svgBuilder.Build();
        doc.Save("OffsetExample.svg");
    }
}
