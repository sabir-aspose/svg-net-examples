using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document and a builder for it
        var document = new SvgDocument();
        var builder   = new SvgDocumentBuilder(document);

        // 2. Add a <defs> section – filter definitions belong here
        builder.AddDefs(defs =>
        {
            // 3. Inside <defs> add a <filter> element (id = "disp")
            defs.AddFilter(filter =>
            {
                filter.Id("disp");

                // 4. Add the <feDisplacementMap> primitive
                filter.AddFeDisplacementMap(fe =>
                {
                    // The second input that provides the displacement map
                    fe.In2("SourceGraphic");          // ← confirmed method
                    // (Other attributes such as Scale, XChannelSelector, etc.
                    // can be set here if needed – they are available on the builder.)
                });
            });
        });

        // 5. Use the filter on a simple rectangle
        builder.AddRect(rect =>
        {
            rect.X(10).Y(10).Width(200).Height(150)
                .Fill("url(#disp)");               // apply the filter
        });

        // 6. Save the SVG
        document.Save("DisplacementMap.svg");
    }
}
